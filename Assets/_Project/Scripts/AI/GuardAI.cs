using UnityEngine;
using UnityEngine.AI;

[RequireComponent(typeof(NavMeshAgent))]
public class GuardAI : MonoBehaviour
{
    private const float DestinationChangeThreshold = 0.01f;
    private const float PlayerSearchInterval = 1f;
    private const float MinimumWaypointReachDistance = 0.01f;
    private const float MinimumAttackInterval = 0.01f;

    public enum GuardState
    {
        Patrol,
        Suspicious,
        Chase,
        Attack,
        Return
    }

    private static readonly int SpeedParameter = Animator.StringToHash("Speed");

    [Header("Referencias")]
    public NavMeshAgent agent;
    public Animator animator;
    public Transform player;
    public Transform patrolRoute;
    public Transform[] waypoints;
    public LayerMask obstacleMask = Physics.DefaultRaycastLayers;

    [Header("Visao")]
    public float visionRange = 12f;
    [Range(0f, 360f)]
    public float visionAngle = 60f;
    public float eyeHeight = 1.5f;

    [Header("Movimento")]
    public float patrolSpeed = 2f;
    public float chaseSpeed = 4.5f;
    public float waypointReachDistance = 0.3f;
    public float rotationSpeed = 540f;

    [Header("Tempos")]
    public float suspiciousChaseDelay = 1f;
    public float suspiciousReturnDelay = 2f;
    public float chaseReturnDelay = 4f;

    [Header("Combate")]
    public float attackRange = 2f;
    public float attackExitRange = 2.5f;
    public int attackDamage = 10;
    public float attackInterval = 1.5f;

    [Header("Depuracao")]
    public bool debugLogs = false;

    public GuardState State { get; private set; } = GuardState.Patrol;

    private Vector3 lastSeenPosition;
    private Vector3 requestedDestination;
    private float stateElapsed;
    private float lastSeenTime = float.NegativeInfinity;
    private float attackElapsed;
    private float playerSearchElapsed;
    private int currentWaypointIndex;
    private bool hasDestination;
    private bool warnedMissingPlayer;
    private bool warnedMissingRoute;
    private bool warnedOffNavMesh;
    private bool warnedInvalidPath;
    private bool warnedMissingHealth;

    private void Awake()
    {
        if (agent == null)
            agent = GetComponent<NavMeshAgent>();

        if (agent == null)
        {
            Debug.LogError($"{name}: GuardAI precisa de um NavMeshAgent.", this);
            enabled = false;
            return;
        }

        agent.updateRotation = false;

        if (animator == null)
            animator = GetComponentInChildren<Animator>();
        if (animator == null)
            Debug.LogWarning($"{name}: Animator nao encontrado; Speed nao sera enviado.", this);

        if (player == null)
            ProcurarPlayer();

        ResolverWaypoints();
        lastSeenPosition = transform.position;

        if (GetComponent<SentinelHealthBar>() == null)
            gameObject.AddComponent<SentinelHealthBar>();
    }

    private void Update()
    {
        if (agent == null || !agent.isActiveAndEnabled)
            return;

        stateElapsed += Time.deltaTime;
        AtualizarReferenciaPlayer();
        bool seesPlayer = GuardPerception.CanSeePlayer(
            transform,
            player,
            visionRange,
            visionAngle,
            eyeHeight,
            obstacleMask);
        if (seesPlayer)
        {
            lastSeenPosition = player.position;
            lastSeenTime = Time.time;
        }

        switch (State)
        {
            case GuardState.Patrol:
                AtualizarPatrulha(seesPlayer);
                break;
            case GuardState.Suspicious:
                AtualizarSuspeita(seesPlayer);
                break;
            case GuardState.Chase:
                AtualizarPerseguicao(seesPlayer);
                break;
            case GuardState.Attack:
                AtualizarAtaque();
                break;
            case GuardState.Return:
                AtualizarRetorno(seesPlayer);
                break;
        }

        if (animator != null)
            animator.SetFloat(SpeedParameter, agent.velocity.magnitude);
    }

    private void AtualizarPatrulha(bool seesPlayer)
    {
        if (seesPlayer)
        {
            ChangeState(GuardState.Suspicious);
            return;
        }

        Transform waypoint = WaypointAtual();
        if (waypoint == null)
        {
            PararAgente();
            return;
        }

        MoverPara(waypoint.position, patrolSpeed);
        GirarPara(waypoint.position);

        if (ChegouAoDestino())
        {
            currentWaypointIndex = (currentWaypointIndex + 1) % waypoints.Length;
            hasDestination = false;
        }
    }

    private void AtualizarSuspeita(bool seesPlayer)
    {
        PararAgente();
        GirarPara(lastSeenPosition);

        if (seesPlayer && stateElapsed >= suspiciousChaseDelay)
        {
            ChangeState(GuardState.Chase);
            return;
        }

        if (!seesPlayer && Time.time - lastSeenTime >= suspiciousReturnDelay)
            ChangeState(GuardState.Return);
    }

    private void AtualizarPerseguicao(bool seesPlayer)
    {
        if (seesPlayer && DistanciaAtePlayer() <= attackRange)
        {
            ChangeState(GuardState.Attack);
            return;
        }

        if (!seesPlayer && Time.time - lastSeenTime >= chaseReturnDelay)
        {
            ChangeState(GuardState.Return);
            return;
        }

        MoverPara(lastSeenPosition, chaseSpeed);
        GirarPara(seesPlayer && player != null ? player.position : lastSeenPosition);
    }

    private void AtualizarAtaque()
    {
        if (player == null || !player.gameObject.activeInHierarchy)
        {
            ChangeState(GuardState.Return);
            return;
        }

        GirarPara(player.position);
        if (DistanciaAtePlayer() > attackExitRange)
        {
            ChangeState(GuardState.Chase);
            return;
        }

        attackElapsed += Time.deltaTime;
        if (attackElapsed < attackInterval)
            return;

        attackElapsed = 0f;
        Health health = player.GetComponentInParent<Health>();
        if (health == null)
        {
            if (!warnedMissingHealth)
            {
                Debug.LogWarning($"{name}: Bip nao possui Health.", this);
                warnedMissingHealth = true;
            }

            return;
        }

        warnedMissingHealth = false;
        health.TakeDamage(attackDamage);
    }

    private void AtualizarRetorno(bool seesPlayer)
    {
        if (seesPlayer)
        {
            ChangeState(GuardState.Chase);
            return;
        }

        Transform waypoint = WaypointAtual();
        if (waypoint == null)
        {
            ChangeState(GuardState.Patrol);
            return;
        }

        MoverPara(waypoint.position, patrolSpeed);
        GirarPara(waypoint.position);
        if (ChegouAoDestino())
            ChangeState(GuardState.Patrol);
    }

    private void ChangeState(GuardState next)
    {
        if (State == next)
            return;

        GuardState previous = State;
        State = next;
        stateElapsed = 0f;
        hasDestination = false;

        if (next == GuardState.Attack)
            attackElapsed = 0f;

        if (agent != null && agent.isActiveAndEnabled && agent.isOnNavMesh)
        {
            bool shouldStop = next == GuardState.Suspicious || next == GuardState.Attack;
            agent.isStopped = shouldStop;
            if (shouldStop)
                agent.ResetPath();
        }

        if (debugLogs)
            Debug.Log($"{name}: {previous} -> {next}", this);
    }

    private void MoverPara(Vector3 destination, float speed)
    {
        agent.speed = speed;

        if (!agent.isOnNavMesh)
        {
            if (!warnedOffNavMesh)
            {
                Debug.LogWarning($"{name}: NavMeshAgent nao esta sobre um NavMesh.", this);
                warnedOffNavMesh = true;
            }

            return;
        }

        agent.isStopped = false;
        if (hasDestination &&
            (requestedDestination - destination).sqrMagnitude < DestinationChangeThreshold)
            return;

        if (!agent.SetDestination(destination))
        {
            if (!warnedInvalidPath)
            {
                Debug.LogWarning($"{name}: nao foi possivel definir destino no NavMesh.", this);
                warnedInvalidPath = true;
            }

            return;
        }

        warnedOffNavMesh = false;
        warnedInvalidPath = false;
        requestedDestination = destination;
        hasDestination = true;
    }

    private void PararAgente()
    {
        if (agent.isOnNavMesh)
            agent.isStopped = true;
        hasDestination = false;
    }

    private bool ChegouAoDestino()
    {
        if (!agent.isOnNavMesh || agent.pathPending)
            return false;

        if (agent.hasPath && agent.remainingDistance <= waypointReachDistance)
            return true;

        return hasDestination &&
               (requestedDestination - transform.position).sqrMagnitude <=
               waypointReachDistance * waypointReachDistance;
    }

    private void GirarPara(Vector3 position)
    {
        Vector3 direction = position - transform.position;
        direction.y = 0f;
        if (direction.sqrMagnitude <= Mathf.Epsilon)
            return;

        Quaternion targetRotation = Quaternion.LookRotation(direction.normalized);
        transform.rotation = Quaternion.RotateTowards(
            transform.rotation,
            targetRotation,
            rotationSpeed * Time.deltaTime);
    }

    private float DistanciaAtePlayer()
    {
        Vector3 difference = player.position - transform.position;
        difference.y = 0f;
        return difference.magnitude;
    }

    private Transform WaypointAtual()
    {
        if (waypoints == null || waypoints.Length == 0)
            return null;

        for (int i = 0; i < waypoints.Length; i++)
        {
            int index = (currentWaypointIndex + i) % waypoints.Length;
            if (waypoints[index] == null)
                continue;

            currentWaypointIndex = index;
            return waypoints[index];
        }

        return null;
    }

    private void ResolverWaypoints()
    {
        if (patrolRoute == null)
        {
            patrolRoute = GuardRouteResolver.FindPatrolRoute(name);
        }

        if (waypoints != null && waypoints.Length > 0)
            return;

        if (patrolRoute != null)
        {
            waypoints = GuardRouteResolver.CollectWaypoints(patrolRoute);
        }

        if (waypoints == null || waypoints.Length == 0)
        {
            if (!warnedMissingRoute)
            {
                Debug.LogWarning($"{name}: rota de patrulha sem waypoints.", this);
                warnedMissingRoute = true;
            }
        }
    }

    private void AtualizarReferenciaPlayer()
    {
        if (player != null && player.gameObject.activeInHierarchy)
            return;

        player = null;
        playerSearchElapsed -= Time.deltaTime;
        if (playerSearchElapsed > 0f)
            return;

        playerSearchElapsed = PlayerSearchInterval;
        ProcurarPlayer();
    }

    private void ProcurarPlayer()
    {
        GameObject playerObject = GameObject.FindGameObjectWithTag("Player");
        if (playerObject != null)
        {
            player = playerObject.transform;
            warnedMissingPlayer = false;
            return;
        }

        if (!warnedMissingPlayer)
        {
            Debug.LogWarning($"{name}: nenhum objeto com a tag Player foi encontrado.", this);
            warnedMissingPlayer = true;
        }
    }

    private void OnValidate()
    {
        int playerLayer = LayerMask.NameToLayer("Player");
        if (playerLayer >= 0)
            obstacleMask.value &= ~(1 << playerLayer);

        visionRange = Mathf.Max(0f, visionRange);
        eyeHeight = Mathf.Max(0f, eyeHeight);
        patrolSpeed = Mathf.Max(0f, patrolSpeed);
        chaseSpeed = Mathf.Max(0f, chaseSpeed);
        waypointReachDistance = Mathf.Max(MinimumWaypointReachDistance, waypointReachDistance);
        rotationSpeed = Mathf.Max(0f, rotationSpeed);
        suspiciousChaseDelay = Mathf.Max(0f, suspiciousChaseDelay);
        suspiciousReturnDelay = Mathf.Max(0f, suspiciousReturnDelay);
        chaseReturnDelay = Mathf.Max(0f, chaseReturnDelay);
        attackRange = Mathf.Max(0f, attackRange);
        attackExitRange = Mathf.Max(attackRange, attackExitRange);
        attackDamage = Mathf.Max(0, attackDamage);
        attackInterval = Mathf.Max(MinimumAttackInterval, attackInterval);
    }

    private void OnDrawGizmosSelected()
    {
        GuardVisionGizmo.Draw(transform, eyeHeight, visionAngle, visionRange);
    }
}

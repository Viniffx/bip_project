using UnityEngine;
using UnityEngine.AI;
using UnityEngine.InputSystem;

[DisallowMultipleComponent]
public class BossController : MonoBehaviour, IStunnable
{
    public enum BossPhase
    {
        Phase1,
        Phase2
    }

    [Header("Referencias")]
    public Animator animator;
    public Health health;
    public NavMeshAgent navMeshAgent;
    public Transform player;

    [Header("Combate")]
    public float shieldRange = 4f;
    public float chargeRange = 10f;
    public float chargeSpeed = 14f;
    public float chargeCooldown = 6f;
    public float spikeCooldown = 8f;
    public int shieldDamage = 20;
    public int chargeDamage = 30;

    [Header("Prefabs")]
    public GameObject spikePrefab;
    public GameObject guardPrefab;
    public GameObject corePrefab;

    [Header("Invocacao")]
    public Transform[] summonPoints;
    public bool wakeUp;
    public float awakenTime = 2f;

    public BossPhase Phase { get; private set; } = BossPhase.Phase1;
    public bool CanBeStunned { get; set; }
    public bool Summoned { get; set; }
    public float NextCharge { get; set; }
    public float NextSpikes { get; set; }

    private IState currentState;

    private void Awake()
    {
        if (health != null)
        {
            health.OnChanged.AddListener(OnHealthChanged);
            health.OnDeath.AddListener(OnDeath);
        }

        NextCharge = Time.time;
        NextSpikes = Time.time;
    }

    private void Start()
    {
        ChangeState(new SleepState(this));
    }

    private void Update()
    {
        currentState?.Tick();

#if UNITY_EDITOR
        Keyboard keyboard = Keyboard.current;
        if (keyboard != null)
        {
            if (keyboard.f1Key.wasPressedThisFrame)
                Wake();
            if (keyboard.f2Key.wasPressedThisFrame && health != null)
                health.TakeDamage(50);
            if (keyboard.f3Key.wasPressedThisFrame)
                TryStun();
        }
#endif
    }

    public void ChangeState(IState state)
    {
        if (state == null)
            return;

        string previousName = currentState?.GetType().Name ?? "None";
        currentState?.Exit();
        currentState = state;
        Debug.Log($"Boss: {previousName} -> {currentState.GetType().Name}");
        currentState.Enter();
    }

    public void Wake()
    {
        wakeUp = true;
    }

    private void OnHealthChanged(int current, int maxHealth)
    {
        if (Phase != BossPhase.Phase1 || maxHealth <= 0)
            return;

        if (current <= maxHealth * 0.5f)
        {
            Phase = BossPhase.Phase2;
            ChangeState(new RoarState(this));
        }
    }

    private void OnDeath()
    {
        ChangeState(new DeathState(this));
    }

    public void TryStun()
    {
        if (!CanBeStunned)
            return;

        ChangeState(new StunState(this));
    }

    public void FacePlayer()
    {
        if (player == null)
            return;

        Vector3 direction = player.position - transform.position;
        direction.y = 0f;
        if (direction.sqrMagnitude <= 0.0001f)
            return;

        transform.rotation = Quaternion.LookRotation(direction.normalized);
    }

    public void HitPlayer(int damage, float range)
    {
        if (player == null)
            return;

        if (Vector3.Distance(transform.position, player.position) > range)
            return;

        Health playerHealth = player.GetComponentInParent<Health>();
        if (playerHealth != null)
            playerHealth.TakeDamage(damage);
    }
}

using UnityEngine;
using UnityEngine.AI;

public class SleepState : BossState
{
    public SleepState(BossController boss) : base(boss) { }

    public override void Enter() { }

    protected override void OnTick()
    {
        if (boss.TryWakeFromPlayer())
            Go(new AwakenState(boss));
    }

    public override void Exit() { }
}

public class AwakenState : BossState
{
    private bool previousInvulnerability;

    public AwakenState(BossController boss) : base(boss) { }

    public override void Enter()
    {
        if (boss.health != null)
        {
            previousInvulnerability = boss.health.invulnerable;
            boss.health.invulnerable = true;
        }

        if (boss.animator != null)
            boss.animator.SetTrigger("Awaken");
    }

    protected override void OnTick()
    {
        if (time >= boss.awakenTime)
            Go(new ChaseState(boss));
    }

    public override void Exit()
    {
        if (boss.health != null)
            boss.health.invulnerable = previousInvulnerability;
    }
}

public class ChaseState : BossState
{
    public ChaseState(BossController boss) : base(boss) { }

    public override void Enter()
    {
        if (boss.navMeshAgent != null)
            boss.navMeshAgent.isStopped = false;
    }

    protected override void OnTick()
    {
        if (boss.player == null)
            return;

        float distance = Vector3.Distance(boss.transform.position, boss.player.position);
        if (boss.navMeshAgent != null && boss.navMeshAgent.isOnNavMesh)
            boss.navMeshAgent.SetDestination(boss.player.position);

        if (distance <= boss.shieldRange)
        {
            Go(new ShieldBashState(boss));
            return;
        }

        if (boss.Phase == BossController.BossPhase.Phase2 && !boss.Summoned)
        {
            Go(new SummonState(boss));
            return;
        }

        if (boss.Phase == BossController.BossPhase.Phase2 && Time.time >= boss.NextSpikes)
        {
            Go(new SpikeRainState(boss));
            return;
        }

        if (distance >= boss.chargeRange && Time.time >= boss.NextCharge)
        {
            boss.NextCharge = Time.time + boss.chargeCooldown;
            int chargeCount = boss.Phase == BossController.BossPhase.Phase2 ? 2 : 1;
            Go(new ChargeState(boss, chargeCount));
        }
    }

    public override void Exit() { }
}

public class ShieldBashState : BossState
{
    private bool hasHit;

    public ShieldBashState(BossController boss) : base(boss) { }

    public override void Enter()
    {
        if (boss.navMeshAgent != null)
        {
            boss.navMeshAgent.isStopped = true;
            boss.navMeshAgent.ResetPath();
        }

        if (boss.animator != null)
            boss.animator.SetTrigger("Strike");
    }

    protected override void OnTick()
    {
        boss.FacePlayer();

        if (!hasHit && time >= 0.6f)
        {
            boss.HitPlayer(boss.shieldDamage, 4.5f);
            hasHit = true;
        }

        if (time >= 1.4f)
            Go(new ChaseState(boss));
    }

    public override void Exit()
    {
        if (boss.navMeshAgent != null)
            boss.navMeshAgent.isStopped = false;
    }
}

public class ChargeState : BossState
{
    private const float AimDuration = 1f;
    private const float ChargeDuration = 1.8f;
    private const float HitRange = 1.5f;

    private readonly int chargesRemaining;
    private Vector3 chargeDirection;
    private bool hasStartedCharge;
    private bool hasHit;
    private float previousAgentSpeed;

    public ChargeState(BossController boss, int chargesRemaining) : base(boss)
    {
        this.chargesRemaining = chargesRemaining;
    }

    public override void Enter()
    {
        if (boss.navMeshAgent != null)
        {
            boss.navMeshAgent.isStopped = true;
            boss.navMeshAgent.ResetPath();
            previousAgentSpeed = boss.navMeshAgent.speed;
            boss.navMeshAgent.speed = boss.chargeSpeed;
        }

        if (boss.animator != null)
            boss.animator.SetTrigger("Charge");
    }

    protected override void OnTick()
    {
        if (!hasStartedCharge)
        {
            boss.FacePlayer();
            if (time < AimDuration)
                return;

            chargeDirection = boss.player != null
                ? boss.player.position - boss.transform.position
                : boss.transform.forward;
            chargeDirection.y = 0f;
            chargeDirection = chargeDirection.sqrMagnitude > 0.0001f
                ? chargeDirection.normalized
                : boss.transform.forward;
            hasStartedCharge = true;

            if (boss.navMeshAgent != null)
                boss.navMeshAgent.isStopped = false;
        }

        if (time < AimDuration + ChargeDuration)
        {
            if (boss.navMeshAgent != null && boss.navMeshAgent.isOnNavMesh)
                boss.navMeshAgent.Move(chargeDirection * boss.chargeSpeed * Time.deltaTime);

            if (!hasHit && boss.player != null &&
                Vector3.Distance(boss.transform.position, boss.player.position) <= HitRange)
            {
                boss.HitPlayer(boss.chargeDamage, HitRange);
                hasHit = true;
            }

            return;
        }

        if (chargesRemaining > 1)
            Go(new ChargeState(boss, chargesRemaining - 1));
        else
            Go(new RecoverState(boss));
    }

    public override void Exit()
    {
        if (boss.navMeshAgent != null)
        {
            boss.navMeshAgent.isStopped = true;
            boss.navMeshAgent.speed = previousAgentSpeed;
        }
    }
}

public class RecoverState : BossState
{
    public RecoverState(BossController boss) : base(boss) { }

    public override void Enter()
    {
        boss.CanBeStunned = true;
        if (boss.navMeshAgent != null)
        {
            boss.navMeshAgent.isStopped = true;
            boss.navMeshAgent.ResetPath();
        }
    }

    protected override void OnTick()
    {
        if (time >= 1.5f)
            Go(new ChaseState(boss));
    }

    public override void Exit()
    {
        boss.CanBeStunned = false;
        if (boss.navMeshAgent != null)
            boss.navMeshAgent.isStopped = false;
    }
}

public class StunState : BossState
{
    public StunState(BossController boss) : base(boss) { }

    public override void Enter()
    {
        if (boss.navMeshAgent != null)
        {
            boss.navMeshAgent.isStopped = true;
            boss.navMeshAgent.ResetPath();
        }

        if (boss.animator != null)
            boss.animator.SetTrigger("Stunned");

        if (boss.health != null)
            boss.health.damageMultiplier = 2f;
    }

    protected override void OnTick()
    {
        if (time >= 3f)
            Go(new ChaseState(boss));
    }

    public override void Exit()
    {
        if (boss.health != null)
            boss.health.damageMultiplier = 1f;

        if (boss.navMeshAgent != null)
            boss.navMeshAgent.isStopped = false;
    }
}

public class RoarState : BossState
{
    private bool previousInvulnerability;

    public RoarState(BossController boss) : base(boss) { }

    public override void Enter()
    {
        if (boss.navMeshAgent != null)
        {
            boss.navMeshAgent.isStopped = true;
            boss.navMeshAgent.ResetPath();
        }

        if (boss.health != null)
        {
            previousInvulnerability = boss.health.invulnerable;
            boss.health.invulnerable = true;
        }

        if (boss.animator != null)
            boss.animator.SetTrigger("Roar");
    }

    protected override void OnTick()
    {
        if (time >= 2f)
            Go(new ChaseState(boss));
    }

    public override void Exit()
    {
        if (boss.health != null)
            boss.health.invulnerable = previousInvulnerability;

        if (boss.navMeshAgent != null)
            boss.navMeshAgent.isStopped = false;
    }
}

public class SummonState : BossState
{
    public SummonState(BossController boss) : base(boss) { }

    public override void Enter()
    {
        boss.Summoned = true;
        if (boss.navMeshAgent != null)
        {
            boss.navMeshAgent.isStopped = true;
            boss.navMeshAgent.ResetPath();
        }

        if (boss.animator != null)
            boss.animator.SetTrigger("Summon");

        if (boss.guardPrefab == null)
        {
            Debug.LogWarning($"{boss.name}: Guard Prefab nao configurado.", boss);
            return;
        }

        if (boss.summonPoints == null || boss.summonPoints.Length == 0)
        {
            Debug.LogWarning($"{boss.name}: nenhum summonPoint configurado.", boss);
            return;
        }

        foreach (Transform summonPoint in boss.summonPoints)
        {
            if (summonPoint == null)
                continue;

            GameObject guardObject = GameObject.Instantiate(
                boss.guardPrefab,
                summonPoint.position,
                summonPoint.rotation);

            GuardAI guardAI = guardObject.GetComponentInChildren<GuardAI>();
            if (guardAI == null)
                guardAI = guardObject.AddComponent<GuardAI>();

            guardAI.player = boss.player;
            guardAI.patrolRoute = null;
            guardAI.waypoints = boss.summonPoints;

            NavMeshAgent agent = guardAI.GetComponent<NavMeshAgent>();
            if (agent != null)
                guardAI.agent = agent;
        }
    }

    protected override void OnTick()
    {
        if (time >= 1.5f)
            Go(new ChaseState(boss));
    }

    public override void Exit()
    {
        if (boss.navMeshAgent != null)
            boss.navMeshAgent.isStopped = false;
    }
}

public class SpikeRainState : BossState
{
    public SpikeRainState(BossController boss) : base(boss) { }

    public override void Enter()
    {
        if (boss.navMeshAgent != null)
        {
            boss.navMeshAgent.isStopped = true;
            boss.navMeshAgent.ResetPath();
        }

        if (boss.animator != null)
            boss.animator.SetTrigger("Slam");

        boss.NextSpikes = Time.time + boss.spikeCooldown;
        if (boss.spikePrefab == null)
        {
            Debug.LogWarning($"{boss.name}: Spike Prefab nao configurado.", boss);
            return;
        }

        if (boss.player == null)
        {
            Debug.LogWarning($"{boss.name}: jogador nao definido; chuva de espinhos cancelada.", boss);
            return;
        }

        for (int i = 0; i < 5; i++)
        {
            Vector2 offset = Random.insideUnitCircle * 4f;
            Vector3 position = boss.player.position + new Vector3(offset.x, 0f, offset.y);
            GameObject markerObject = GameObject.Instantiate(
                boss.spikePrefab,
                position,
                Quaternion.identity);

            SpikeMarker marker = markerObject.GetComponent<SpikeMarker>();
            if (marker == null)
                marker = markerObject.AddComponent<SpikeMarker>();

            marker.player = boss.player;
        }
    }

    protected override void OnTick()
    {
        if (time >= 1.2f)
            Go(new ChaseState(boss));
    }

    public override void Exit()
    {
        if (boss.navMeshAgent != null)
            boss.navMeshAgent.isStopped = false;
    }
}

public class DeathState : BossState
{
    public DeathState(BossController boss) : base(boss) { }

    public override void Enter()
    {
        if (boss.navMeshAgent != null)
        {
            boss.navMeshAgent.isStopped = true;
            boss.navMeshAgent.ResetPath();
        }

        if (boss.animator != null)
            boss.animator.SetTrigger("Death");

        bool firstDefeat = !QuestFlags.BossDefeated;
        QuestFlags.BossDefeated = true;

        if (firstDefeat && boss.corePrefab != null)
        {
            GameObject core = GameObject.Instantiate(
                boss.corePrefab,
                boss.transform.position + Vector3.up,
                boss.transform.rotation);
            if (core.GetComponent<NucleoPickup>() == null)
                core.AddComponent<NucleoPickup>();
        }
        else if (firstDefeat)
        {
            Debug.LogWarning($"{boss.name}: Core Prefab nao configurado.", boss);
        }
    }

    protected override void OnTick() { }
    public override void Exit() { }
}

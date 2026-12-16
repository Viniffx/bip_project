using UnityEngine;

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
            if (elapsedTime < AimDuration)
                return;

            chargeDirection = boss.player != null
                ? boss.player.position - boss.transform.position
                : boss.transform.forward;
            chargeDirection.y = 0f;
            chargeDirection = chargeDirection.sqrMagnitude > BossStateTuning.MinimumDirectionSqrMagnitude
                ? chargeDirection.normalized
                : boss.transform.forward;
            hasStartedCharge = true;

            if (boss.navMeshAgent != null)
                boss.navMeshAgent.isStopped = false;
        }

        if (elapsedTime < AimDuration + ChargeDuration)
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

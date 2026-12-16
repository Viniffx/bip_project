using UnityEngine;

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

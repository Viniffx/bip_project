using UnityEngine;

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
            boss.health.damageMultiplier = BossStateTuning.StunnedDamageMultiplier;
    }

    protected override void OnTick()
    {
        if (elapsedTime >= BossStateTuning.StunDuration)
            Go(new ChaseState(boss));
    }

    public override void Exit()
    {
        if (boss.health != null)
            boss.health.damageMultiplier = BossStateTuning.DefaultDamageMultiplier;

        if (boss.navMeshAgent != null)
            boss.navMeshAgent.isStopped = false;
    }
}

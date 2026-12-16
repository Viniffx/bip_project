using UnityEngine;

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
        if (elapsedTime >= BossStateTuning.RecoverDuration)
            Go(new ChaseState(boss));
    }

    public override void Exit()
    {
        boss.CanBeStunned = false;
        if (boss.navMeshAgent != null)
            boss.navMeshAgent.isStopped = false;
    }
}

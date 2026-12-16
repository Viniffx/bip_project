using UnityEngine;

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
        if (elapsedTime >= BossStateTuning.RoarDuration)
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

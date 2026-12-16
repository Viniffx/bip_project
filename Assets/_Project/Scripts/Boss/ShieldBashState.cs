using UnityEngine;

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

        if (!hasHit && elapsedTime >= BossStateTuning.ShieldBashHitTime)
        {
            boss.HitPlayer(boss.shieldDamage, BossStateTuning.ShieldHitRange);
            hasHit = true;
        }

        if (elapsedTime >= BossStateTuning.ShieldBashDuration)
            Go(new ChaseState(boss));
    }

    public override void Exit()
    {
        if (boss.navMeshAgent != null)
            boss.navMeshAgent.isStopped = false;
    }
}

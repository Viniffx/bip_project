using UnityEngine;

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
        if (elapsedTime >= boss.awakenTime)
            Go(new ChaseState(boss));
    }

    public override void Exit()
    {
        if (boss.health != null)
            boss.health.invulnerable = previousInvulnerability;
    }
}

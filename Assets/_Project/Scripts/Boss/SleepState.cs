using UnityEngine;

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

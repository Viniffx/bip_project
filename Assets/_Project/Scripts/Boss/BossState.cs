using UnityEngine;

public abstract class BossState : IState
{
    protected readonly BossController boss;
    protected float elapsedTime;

    protected BossState(BossController boss)
    {
        this.boss = boss;
    }

    public abstract void Enter();

    public void Tick()
    {
        elapsedTime += Time.deltaTime;
        OnTick();
    }

    protected abstract void OnTick();
    public abstract void Exit();

    protected void Go(IState state)
    {
        boss.ChangeState(state);
    }
}

using System.Collections;
using UnityEngine;

public abstract class BossState : IState
{
    protected readonly BossController boss;
    public float time;

    protected BossState(BossController boss)
    {
        this.boss = boss;
    }

    public abstract void Enter();

    public void Tick()
    {
        time += Time.deltaTime;
        OnTick();
    }

    protected abstract void OnTick();
    public abstract void Exit();

    protected void Go(IState state)
    {
        boss.ChangeState(state);
    }

    protected void ChaseAfter(float seconds)
    {
        boss.StartCoroutine(ChaseAfterRoutine(seconds));
    }

    private IEnumerator ChaseAfterRoutine(float seconds)
    {
        yield return new WaitForSeconds(seconds);
        Go(new ChaseState(boss));
    }
}

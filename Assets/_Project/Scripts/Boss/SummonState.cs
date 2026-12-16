using UnityEngine;
using UnityEngine.AI;

public class SummonState : BossState
{
    public SummonState(BossController boss) : base(boss) { }

    public override void Enter()
    {
        boss.Summoned = true;
        if (boss.navMeshAgent != null)
        {
            boss.navMeshAgent.isStopped = true;
            boss.navMeshAgent.ResetPath();
        }

        if (boss.animator != null)
            boss.animator.SetTrigger("Summon");

        if (boss.guardPrefab == null)
        {
            Debug.LogWarning($"{boss.name}: Guard Prefab nao configurado.", boss);
            return;
        }

        if (boss.summonPoints == null || boss.summonPoints.Length == 0)
        {
            Debug.LogWarning($"{boss.name}: nenhum summonPoint configurado.", boss);
            return;
        }

        foreach (Transform summonPoint in boss.summonPoints)
        {
            if (summonPoint == null)
                continue;

            GameObject guardObject = GameObject.Instantiate(
                boss.guardPrefab,
                summonPoint.position,
                summonPoint.rotation);

            GuardAI guardAI = guardObject.GetComponentInChildren<GuardAI>();
            if (guardAI == null)
                guardAI = guardObject.AddComponent<GuardAI>();

            guardAI.player = boss.player;
            guardAI.patrolRoute = null;
            guardAI.waypoints = boss.summonPoints;

            NavMeshAgent agent = guardAI.GetComponent<NavMeshAgent>();
            if (agent != null)
                guardAI.agent = agent;
        }
    }

    protected override void OnTick()
    {
        if (elapsedTime >= BossStateTuning.SummonDuration)
            Go(new ChaseState(boss));
    }

    public override void Exit()
    {
        if (boss.navMeshAgent != null)
            boss.navMeshAgent.isStopped = false;
    }
}

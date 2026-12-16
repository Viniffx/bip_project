using UnityEngine;

public class DeathState : BossState
{
    public DeathState(BossController boss) : base(boss) { }

    public override void Enter()
    {
        if (boss.navMeshAgent != null)
        {
            boss.navMeshAgent.isStopped = true;
            boss.navMeshAgent.ResetPath();
        }

        if (boss.animator != null)
            boss.animator.SetTrigger("Death");

        bool firstDefeat = !QuestFlags.BossDefeated;
        QuestFlags.BossDefeated = true;

        if (firstDefeat && boss.corePrefab != null)
        {
            GameObject core = GameObject.Instantiate(
                boss.corePrefab,
                boss.transform.position + Vector3.up,
                boss.transform.rotation);
            if (core.GetComponent<NucleoPickup>() == null)
                core.AddComponent<NucleoPickup>();
        }
        else if (firstDefeat)
        {
            Debug.LogWarning($"{boss.name}: Core Prefab nao configurado.", boss);
        }
    }

    protected override void OnTick() { }
    public override void Exit() { }
}

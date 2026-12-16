using UnityEngine;

public class SpikeRainState : BossState
{
    public SpikeRainState(BossController boss) : base(boss) { }

    public override void Enter()
    {
        if (boss.navMeshAgent != null)
        {
            boss.navMeshAgent.isStopped = true;
            boss.navMeshAgent.ResetPath();
        }

        if (boss.animator != null)
            boss.animator.SetTrigger("Slam");

        boss.NextSpikes = Time.time + boss.spikeCooldown;
        if (boss.spikePrefab == null)
        {
            Debug.LogWarning($"{boss.name}: Spike Prefab nao configurado.", boss);
            return;
        }

        if (boss.player == null)
        {
            Debug.LogWarning($"{boss.name}: jogador nao definido; chuva de espinhos cancelada.", boss);
            return;
        }

        for (int i = 0; i < BossStateTuning.SpikeCount; i++)
        {
            Vector2 offset = Random.insideUnitCircle * BossStateTuning.SpikeScatterRadius;
            Vector3 position = boss.player.position + new Vector3(offset.x, 0f, offset.y);
            GameObject markerObject = GameObject.Instantiate(
                boss.spikePrefab,
                position,
                Quaternion.identity);

            SpikeMarker marker = markerObject.GetComponent<SpikeMarker>();
            if (marker == null)
                marker = markerObject.AddComponent<SpikeMarker>();

            marker.player = boss.player;
        }
    }

    protected override void OnTick()
    {
        if (elapsedTime >= BossStateTuning.SpikeRainDuration)
            Go(new ChaseState(boss));
    }

    public override void Exit()
    {
        if (boss.navMeshAgent != null)
            boss.navMeshAgent.isStopped = false;
    }
}

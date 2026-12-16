using UnityEngine;

internal sealed class LightPulseLauncher
{
    private readonly Object logContext;
    private float nextPulseTime;

    internal LightPulseLauncher(Object logContext)
    {
        this.logContext = logContext;
    }

    internal void TryFire(Transform firePoint, GameObject pulsePrefab, float cooldown, float speed)
    {
        if (!QuestFlags.HasLightPulse || Time.time < nextPulseTime)
            return;

        if (firePoint == null || pulsePrefab == null)
        {
            Debug.LogError("PlayerCombat precisa de FirePoint e do prefab LightPulse.", logContext);
            return;
        }

        GameObject pulse = Object.Instantiate(pulsePrefab, firePoint.position, firePoint.rotation);
        Rigidbody body = pulse.GetComponent<Rigidbody>();
        if (body == null)
        {
            Debug.LogError("O prefab LightPulse precisa de Rigidbody.", pulse);
            Object.Destroy(pulse);
            return;
        }

        body.linearVelocity = firePoint.forward * speed;
        nextPulseTime = Time.time + cooldown;
    }
}

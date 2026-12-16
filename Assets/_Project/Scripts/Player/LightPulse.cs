using UnityEngine;

public class LightPulse : MonoBehaviour
{
    private const float MinimumLifetimeSeconds = 0.01f;

    [Header("Pulso de Luz")]
    public int damage = 15;
    public float lifetime = 3f;

    private bool hasHit;

    private void Start()
    {
        Destroy(gameObject, Mathf.Max(MinimumLifetimeSeconds, lifetime));
    }

    private void OnTriggerEnter(Collider other)
    {
        if (hasHit || other.isTrigger)
            return;

        if (other.GetComponentInParent<PlayerMovement>() != null ||
            other.transform.root.CompareTag("Player"))
            return;

        hasHit = true;
        Health health = other.GetComponentInParent<Health>();
        if (health != null)
            health.TakeDamage(damage);

        IStunnable stunnable = other.GetComponentInParent<IStunnable>();
        if (stunnable != null)
            stunnable.TryStun();

        Destroy(gameObject);
    }
}

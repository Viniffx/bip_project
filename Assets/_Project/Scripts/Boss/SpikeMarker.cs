using System.Collections;
using UnityEngine;

public class SpikeMarker : MonoBehaviour
{
    [Header("Espinhos")]
    public GameObject spikeVisual;
    public Transform player;
    public float warningDuration = 1f;
    public float damageRange = 1.2f;
    public int damage = 15;
    public float activeDuration = 0.6f;

    private Renderer[] spikeRenderers;

    private void Awake()
    {
        if (spikeVisual == gameObject)
            spikeVisual = null;

        if (spikeVisual == null)
        {
            spikeRenderers = GetComponentsInChildren<Renderer>(true);
            if (spikeRenderers.Length == 0)
                Debug.LogWarning($"{name}: SpikeMarker nao tem visual configurado.", this);
        }

        SetSpikeVisible(false);
    }

    private void Start()
    {
        StartCoroutine(ActivateSpikes());
    }

    private IEnumerator ActivateSpikes()
    {
        yield return new WaitForSeconds(Mathf.Max(0f, warningDuration));

        SetSpikeVisible(true);

        DamagePlayerInRange();
        yield return new WaitForSeconds(Mathf.Max(0f, activeDuration));
        Destroy(gameObject);
    }

    private void DamagePlayerInRange()
    {
        if (player == null)
        {
            GameObject playerObject = GameObject.FindGameObjectWithTag("Player");
            if (playerObject != null)
                player = playerObject.transform;
        }

        if (player == null || Vector3.Distance(transform.position, player.position) > damageRange)
            return;

        Health playerHealth = player.GetComponentInParent<Health>();
        if (playerHealth != null)
        {
            playerHealth.TakeDamage(damage);
            return;
        }

        Debug.LogWarning($"{name}: Player nao possui Health.", this);
    }

    private void SetSpikeVisible(bool visible)
    {
        if (spikeVisual != null)
        {
            spikeVisual.SetActive(visible);
            return;
        }

        if (spikeRenderers == null)
            spikeRenderers = GetComponentsInChildren<Renderer>(true);

        foreach (Renderer spikeRenderer in spikeRenderers)
        {
            if (spikeRenderer != null)
                spikeRenderer.enabled = visible;
        }
    }
}

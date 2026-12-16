using UnityEngine;

public class NucleoPickup : MonoBehaviour
{
    [Header("Coleta")]
    public float pickupDistance = 2f;

    private Transform player;

    private void Awake()
    {
        BossController bossController = Object.FindFirstObjectByType<BossController>();
        if (bossController != null)
            player = bossController.player;
    }

    private void Update()
    {
        if (!QuestFlags.BossDefeated || QuestFlags.HasAuroraCore)
            return;

        if (player == null || !player.gameObject.activeInHierarchy)
        {
            GameObject playerObject = GameObject.FindGameObjectWithTag("Player");
            if (playerObject == null)
                return;

            player = playerObject.transform;
        }

        DialogueUI dialogueUI = DialogueUI.Instance;
        if (dialogueUI == null || dialogueUI.Busy)
            return;

        Vector3 offset = player.position - transform.position;
        if (offset.sqrMagnitude > pickupDistance * pickupDistance)
            return;

        if (!dialogueUI.ShowMessage("Núcleo Aurora", "Núcleo Aurora recuperado."))
            return;

        QuestFlags.HasAuroraCore = true;
        Destroy(gameObject);
    }

    private void OnValidate()
    {
        pickupDistance = Mathf.Max(0.1f, pickupDistance);
    }
}

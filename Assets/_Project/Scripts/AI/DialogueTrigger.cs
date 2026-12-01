using UnityEngine;

public class DialogueTrigger : MonoBehaviour
{
    [Header("Interação")]
    public DialogueData dialogueData;
    public Transform player;
    public float interactionDistance = 3f;

    private void Awake()
    {
        if (dialogueData == null)
            Debug.LogError("DialogueTrigger precisa de DialogueData.", this);
        if (player == null)
            Debug.LogError("DialogueTrigger precisa da referência do Bip.", this);
    }

    private void Update()
    {
        if (dialogueData == null || player == null)
            return;

        DialogueUI dialogueUI = DialogueUI.Instance;
        if (dialogueUI == null ||
            dialogueUI.Busy ||
            !dialogueUI.InteractPerformedThisFrame)
            return;

        Vector3 offset = player.position - transform.position;
        offset.y = 0f;
        float distance = Mathf.Max(0f, interactionDistance);

        if (offset.sqrMagnitude <= distance * distance)
            dialogueUI.Open(dialogueData);
    }
}

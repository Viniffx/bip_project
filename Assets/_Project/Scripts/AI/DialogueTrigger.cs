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
        if (!PodeAbrirDialogo(out DialogueUI dialogueUI))
            return;

        if (!JogadorDentroDaDistancia())
            return;

        dialogueUI.Open(dialogueData);
    }

    private bool PodeAbrirDialogo(out DialogueUI dialogueUI)
    {
        dialogueUI = null;
        if (dialogueData == null || player == null)
            return false;

        dialogueUI = DialogueUI.Instance;
        return dialogueUI != null &&
               !dialogueUI.Busy &&
               dialogueUI.InteractPerformedThisFrame;
    }

    private bool JogadorDentroDaDistancia()
    {
        Vector3 offset = player.position - transform.position;
        offset.y = 0f;
        float distance = Mathf.Max(0f, interactionDistance);
        return offset.sqrMagnitude <= distance * distance;
    }
}

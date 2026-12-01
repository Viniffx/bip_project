using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

public class DialogueUI : MonoBehaviour
{
    [Header("Referencias")]
    public GameObject dialoguePanel;
    public TMP_Text nameText;
    public TMP_Text lineText;
    public PlayerMovement playerMovement;

    public static DialogueUI Instance { get; private set; }
    public bool Busy =>
        (dialoguePanel != null && dialoguePanel.activeSelf) ||
        Time.frameCount == busyFrame;
    public bool InteractPerformedThisFrame =>
        interactAction != null && interactAction.WasPerformedThisFrame();

    private InputAction interactAction;
    private DialogueData activeDialogue;
    private int lineIndex;
    private int busyFrame = -1;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Debug.LogError("Ja existe outra instancia de DialogueUI.", this);
            enabled = false;
            return;
        }

        Instance = this;

        if (InputSystem.actions == null)
        {
            Debug.LogError("Nenhum asset de Input Actions esta configurado.", this);
            return;
        }

        interactAction = InputSystem.actions.FindAction("Interact", false);
        if (interactAction == null)
            Debug.LogError("A acao Interact nao foi encontrada.", this);
    }

    private void OnEnable()
    {
        if (interactAction != null)
            interactAction.Enable();
    }

    private void OnDisable()
    {
        if (interactAction != null)
            interactAction.Disable();

        if (dialoguePanel != null && dialoguePanel.activeSelf)
        {
            dialoguePanel.SetActive(false);
            if (playerMovement != null)
                playerMovement.enabled = true;
            activeDialogue = null;
            busyFrame = Time.frameCount;
        }

        if (Instance == this)
            Instance = null;
    }

    private void Update()
    {
        if (interactAction == null ||
            dialoguePanel == null ||
            !dialoguePanel.activeSelf ||
            Time.frameCount == busyFrame)
            return;

        if (InteractPerformedThisFrame)
            AvancarFala();
    }

    public void Open(DialogueData dialogue)
    {
        if (dialogue == null)
        {
            Debug.LogError("DialogueUI recebeu um DialogueData nulo.", this);
            return;
        }

        if (dialogue.lines == null || dialogue.lines.Count == 0)
        {
            Debug.LogError("O DialogueData nao possui falas.", dialogue);
            return;
        }

        if (dialoguePanel == null ||
            nameText == null ||
            lineText == null ||
            playerMovement == null ||
            interactAction == null)
        {
            Debug.LogError("DialogueUI precisa do painel, textos, PlayerMovement e ação Interact.", this);
            return;
        }

        activeDialogue = dialogue;
        lineIndex = 0;
        nameText.text = dialogue.speakerName;
        lineText.text = dialogue.lines[lineIndex];
        playerMovement.enabled = false;
        dialoguePanel.SetActive(true);
        busyFrame = Time.frameCount;
    }

    private void AvancarFala()
    {
        if (activeDialogue == null)
        {
            Debug.LogError("O painel esta aberto sem um dialogo ativo.", this);
            FecharDialogo(null);
            return;
        }

        if (lineIndex + 1 < activeDialogue.lines.Count)
        {
            lineIndex++;
            lineText.text = activeDialogue.lines[lineIndex];
            return;
        }

        FecharDialogo(activeDialogue);
    }

    private void FecharDialogo(DialogueData dialogue)
    {
        dialoguePanel.SetActive(false);
        activeDialogue = null;
        playerMovement.enabled = true;

        if (dialogue != null && dialogue.unlocksLightPulse)
            QuestFlags.HasLightPulse = true;

        busyFrame = Time.frameCount;
    }
}

using System.Collections.Generic;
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
    public PlayerCombat playerCombat;

    public static DialogueUI Instance { get; private set; }
    public bool Busy =>
        (dialoguePanel != null && dialoguePanel.activeSelf) ||
        Time.frameCount == busyFrame;
    public bool InteractPerformedThisFrame =>
        interactAction != null && interactAction.WasPerformedThisFrame();

    private InputAction interactAction;
    private IReadOnlyList<string> activeLines;
    private bool unlocksLightPulseOnClose;
    private int lineIndex;
    private int busyFrame = -1;
    private bool movementWasEnabled;
    private bool combatWasEnabled;
    private bool playerControlsLocked;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Debug.LogError("Ja existe outra instancia de DialogueUI.", this);
            enabled = false;
            return;
        }

        Instance = this;
        ResolverPlayerCombat();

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

        bool wasOpen = dialoguePanel != null && dialoguePanel.activeSelf;
        if (wasOpen)
            dialoguePanel.SetActive(false);

        activeLines = null;
        unlocksLightPulseOnClose = false;
        RestorePlayerControls();

        if (wasOpen)
            busyFrame = Time.frameCount;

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

        AbrirFalas(dialogue.speakerName, dialogue.lines, dialogue.unlocksLightPulse);
    }

    public bool ShowMessage(string speakerName, string message)
    {
        if (string.IsNullOrWhiteSpace(message))
        {
            Debug.LogError("DialogueUI recebeu uma mensagem vazia.", this);
            return false;
        }

        return AbrirFalas(speakerName, new[] { message }, false);
    }

    private bool AbrirFalas(
        string speakerName,
        IReadOnlyList<string> lines,
        bool unlocksLightPulse)
    {
        if (lines == null || lines.Count == 0)
        {
            Debug.LogError("DialogueUI nao pode abrir uma lista de falas vazia.", this);
            return false;
        }

        if (Busy)
            return false;

        if (dialoguePanel == null ||
            nameText == null ||
            lineText == null ||
            playerMovement == null ||
            interactAction == null)
        {
            Debug.LogError("DialogueUI precisa do painel, textos, PlayerMovement e acao Interact.", this);
            return false;
        }

        activeLines = lines;
        lineIndex = 0;
        unlocksLightPulseOnClose = unlocksLightPulse;
        nameText.text = speakerName;
        lineText.text = activeLines[lineIndex];
        LockPlayerControls();
        dialoguePanel.SetActive(true);
        busyFrame = Time.frameCount;
        return true;
    }

    private void AvancarFala()
    {
        if (activeLines == null || activeLines.Count == 0)
        {
            Debug.LogError("O painel esta aberto sem falas ativas.", this);
            FecharDialogo();
            return;
        }

        if (lineIndex + 1 < activeLines.Count)
        {
            lineIndex++;
            lineText.text = activeLines[lineIndex];
            return;
        }

        FecharDialogo();
    }

    private void FecharDialogo()
    {
        bool unlocksLightPulse = unlocksLightPulseOnClose;
        dialoguePanel.SetActive(false);
        activeLines = null;
        unlocksLightPulseOnClose = false;
        RestorePlayerControls();

        if (unlocksLightPulse)
            QuestFlags.HasLightPulse = true;

        busyFrame = Time.frameCount;
    }

    private void LockPlayerControls()
    {
        if (playerControlsLocked)
            return;

        ResolverPlayerCombat();
        movementWasEnabled = playerMovement.enabled;
        combatWasEnabled = playerCombat != null && playerCombat.enabled;
        playerControlsLocked = true;

        playerMovement.enabled = false;
        if (playerCombat != null)
            playerCombat.enabled = false;
    }

    private void RestorePlayerControls()
    {
        if (!playerControlsLocked)
            return;

        playerControlsLocked = false;
        if (playerMovement != null)
            playerMovement.enabled = movementWasEnabled;
        if (playerCombat != null)
            playerCombat.enabled = combatWasEnabled;
    }

    private void ResolverPlayerCombat()
    {
        if (playerCombat != null || playerMovement == null)
            return;

        playerCombat = playerMovement.GetComponent<PlayerCombat>();
        if (playerCombat == null)
            playerCombat = playerMovement.GetComponentInParent<PlayerCombat>();
        if (playerCombat == null)
            playerCombat = playerMovement.GetComponentInChildren<PlayerCombat>(true);
    }
}

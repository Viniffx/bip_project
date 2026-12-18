using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.Playables;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class PauseMenu : MonoBehaviour
{
    [Header("Interface")]
    public GameObject pausePanel;
    public Button continueButton;
    public Button mainMenuButton;
    public Button quitButton;

    [Header("Referências do jogador")]
    public PlayerMovement playerMovement;
    public PlayerCombat playerCombat;
    public PlayerCameraController playerCameraController;

    [Header("Bloqueios")]
    public DialogueUI dialogueUI;
    public GameEndScreenController gameEndScreenController;

    private bool movementWasEnabled;
    private bool combatWasEnabled;
    private bool cameraWasEnabled;
    private bool cutsceneIsActive;
    private bool isPaused;

    private void Awake()
    {
        ResolverReferencias();
    }

    private void OnEnable()
    {
        if (continueButton != null)
        {
            continueButton.onClick.RemoveListener(Continuar);
            continueButton.onClick.AddListener(Continuar);
        }

        if (mainMenuButton != null)
        {
            mainMenuButton.onClick.RemoveListener(VoltarAoMenuInicial);
            mainMenuButton.onClick.AddListener(VoltarAoMenuInicial);
        }

        if (quitButton != null)
        {
            quitButton.onClick.RemoveListener(SairDoJogo);
            quitButton.onClick.AddListener(SairDoJogo);
        }
    }

    private void OnDisable()
    {
        if (continueButton != null)
            continueButton.onClick.RemoveListener(Continuar);
        if (mainMenuButton != null)
            mainMenuButton.onClick.RemoveListener(VoltarAoMenuInicial);
        if (quitButton != null)
            quitButton.onClick.RemoveListener(SairDoJogo);

        if (!isPaused)
            return;

        isPaused = false;
        Time.timeScale = 1f;
        RestaurarControlesDoJogador();
        LiberarCursor();
    }

    private void Update()
    {
        if (Keyboard.current == null || !Keyboard.current.escapeKey.wasPressedThisFrame)
            return;

        if (isPaused)
        {
            Continuar();
            return;
        }

        if (PodePausar())
            Pausar();
    }

    public void DefinirCutsceneAtiva(bool ativa)
    {
        cutsceneIsActive = ativa;
    }

    private bool PodePausar()
    {
        if (cutsceneIsActive || HaCutsceneEmExecucao())
            return false;

        DialogueUI activeDialogue = dialogueUI != null ? dialogueUI : DialogueUI.Instance;
        if (activeDialogue != null && activeDialogue.Busy)
            return false;

        if (gameEndScreenController != null &&
            (PainelVisivel(gameEndScreenController.dimBackground) ||
             PainelVisivel(gameEndScreenController.gameOverPanel) ||
             PainelVisivel(gameEndScreenController.victoryPanel)))
        {
            return false;
        }

        if ((playerMovement != null && !playerMovement.enabled) ||
            (playerCameraController != null && !playerCameraController.enabled))
        {
            return false;
        }

        return pausePanel != null;
    }

    private void Pausar()
    {
        movementWasEnabled = playerMovement != null && playerMovement.enabled;
        combatWasEnabled = playerCombat != null && playerCombat.enabled;
        cameraWasEnabled = playerCameraController != null && playerCameraController.enabled;
        isPaused = true;

        if (playerMovement != null)
            playerMovement.enabled = false;
        if (playerCombat != null)
            playerCombat.enabled = false;
        if (playerCameraController != null)
            playerCameraController.enabled = false;

        Time.timeScale = 0f;
        LiberarCursor();
        pausePanel.SetActive(true);

        if (continueButton != null && EventSystem.current != null)
            EventSystem.current.SetSelectedGameObject(continueButton.gameObject);
    }

    private void Continuar()
    {
        if (!isPaused)
            return;

        if (pausePanel != null)
            pausePanel.SetActive(false);

        Time.timeScale = 1f;
        RestaurarControlesDoJogador();
        isPaused = false;
        CapturarCursor();

        if (EventSystem.current != null)
            EventSystem.current.SetSelectedGameObject(null);
    }

    private void VoltarAoMenuInicial()
    {
        isPaused = false;
        Time.timeScale = 1f;
        LiberarCursor();
        SceneManager.LoadScene("MainMenu", LoadSceneMode.Single);
    }

    private void SairDoJogo()
    {
        Time.timeScale = 1f;
        LiberarCursor();

#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }

    private void RestaurarControlesDoJogador()
    {
        if (playerMovement != null)
            playerMovement.enabled = movementWasEnabled;
        if (playerCombat != null)
            playerCombat.enabled = combatWasEnabled;
        if (playerCameraController != null)
            playerCameraController.enabled = cameraWasEnabled;
    }

    private void ResolverReferencias()
    {
        if (playerMovement == null)
            playerMovement = Object.FindFirstObjectByType<PlayerMovement>();
        if (playerCombat == null)
            playerCombat = Object.FindFirstObjectByType<PlayerCombat>();
        if (playerCameraController == null)
            playerCameraController = Object.FindFirstObjectByType<PlayerCameraController>();
        if (dialogueUI == null)
            dialogueUI = DialogueUI.Instance != null
                ? DialogueUI.Instance
                : Object.FindFirstObjectByType<DialogueUI>();
        if (gameEndScreenController == null)
            gameEndScreenController = Object.FindFirstObjectByType<GameEndScreenController>();
    }

    private static bool HaCutsceneEmExecucao()
    {
        PlayableDirector[] directors = Object.FindObjectsByType<PlayableDirector>(
            FindObjectsSortMode.None);
        foreach (PlayableDirector director in directors)
        {
            PlayableGraph graph = director.playableGraph;
            if (graph.IsValid() && graph.IsPlaying())
                return true;
        }

        return false;
    }

    private static bool PainelVisivel(GameObject panel)
    {
        return panel != null && panel.activeInHierarchy;
    }

    private static void CapturarCursor()
    {
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    private static void LiberarCursor()
    {
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }
}

using System.IO;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MainMenuController : MonoBehaviour
{
    [Header("Referencias")]
    public GameObject mainPanel;
    public GameObject controlsPanel;
    public GameObject creditsPanel;
    public Button startButton;
    public Button controlsButton;
    public Button creditsButton;
    public Button quitButton;
    public Button backButton;
    public Button closeCreditsButton;

    [Header("Cena")]
    public string gameplaySceneName = "SampleScene";

#if UNITY_EDITOR
    private void OnValidate()
    {
        if (Application.isPlaying)
            return;

        if (string.IsNullOrWhiteSpace(gameplaySceneName))
        {
            Debug.LogError("MainMenuController precisa do nome da cena do jogo.", this);
            return;
        }

        foreach (UnityEditor.EditorBuildSettingsScene scene in UnityEditor.EditorBuildSettings.scenes)
        {
            if (scene.enabled &&
                Path.GetFileNameWithoutExtension(scene.path) == gameplaySceneName)
                return;
        }

        Debug.LogError(
            $"A cena '{gameplaySceneName}' nao esta habilitada no Build Settings.",
            this);
    }
#endif

    private void Awake()
    {
        MostrarPainelInicial();
    }

    private void OnEnable()
    {
        if (startButton != null)
            startButton.onClick.AddListener(StartGame);
        if (controlsButton != null)
            controlsButton.onClick.AddListener(ShowControls);
        if (creditsButton != null)
            creditsButton.onClick.AddListener(OpenCredits);
        if (quitButton != null)
            quitButton.onClick.AddListener(QuitGame);
        if (backButton != null)
            backButton.onClick.AddListener(ShowMainMenu);
        if (closeCreditsButton != null)
            closeCreditsButton.onClick.AddListener(CloseCredits);
    }

    private void Start()
    {
        Time.timeScale = 1f;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        if (startButton != null && EventSystem.current != null)
            EventSystem.current.SetSelectedGameObject(startButton.gameObject);
    }

    private void OnDisable()
    {
        if (startButton != null)
            startButton.onClick.RemoveListener(StartGame);
        if (controlsButton != null)
            controlsButton.onClick.RemoveListener(ShowControls);
        if (creditsButton != null)
            creditsButton.onClick.RemoveListener(OpenCredits);
        if (quitButton != null)
            quitButton.onClick.RemoveListener(QuitGame);
        if (backButton != null)
            backButton.onClick.RemoveListener(ShowMainMenu);
        if (closeCreditsButton != null)
            closeCreditsButton.onClick.RemoveListener(CloseCredits);
    }

    public void StartGame()
    {
        if (string.IsNullOrWhiteSpace(gameplaySceneName))
        {
            Debug.LogError("MainMenuController precisa do nome da cena do jogo.", this);
            return;
        }

        QuestFlags.ResetForNewRun();
        SceneManager.LoadScene(gameplaySceneName, LoadSceneMode.Single);
    }

    public void OpenCredits()
    {
        DefinirAtivo(mainPanel, false);
        DefinirAtivo(controlsPanel, false);
        DefinirAtivo(creditsPanel, true);
        Selecionar(closeCreditsButton);
    }

    public void CloseCredits()
    {
        DefinirAtivo(creditsPanel, false);
        DefinirAtivo(controlsPanel, false);
        DefinirAtivo(mainPanel, true);
        Selecionar(creditsButton);
    }

    public void QuitGame()
    {
        Application.Quit();

#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#endif
    }

    private void ShowControls()
    {
        DefinirAtivo(mainPanel, false);
        DefinirAtivo(creditsPanel, false);
        DefinirAtivo(controlsPanel, true);
        Selecionar(backButton);
    }

    private void ShowMainMenu()
    {
        DefinirAtivo(controlsPanel, false);
        DefinirAtivo(creditsPanel, false);
        DefinirAtivo(mainPanel, true);
        Selecionar(controlsButton);
    }

    private void MostrarPainelInicial()
    {
        DefinirAtivo(mainPanel, true);
        DefinirAtivo(controlsPanel, false);
        DefinirAtivo(creditsPanel, false);
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    private static void DefinirAtivo(GameObject panel, bool ativo)
    {
        if (panel != null)
            panel.SetActive(ativo);
    }

    private static void Selecionar(Selectable selectable)
    {
        if (selectable != null && EventSystem.current != null)
            EventSystem.current.SetSelectedGameObject(selectable.gameObject);
    }
}

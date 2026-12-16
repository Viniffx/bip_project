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
    public Button startButton;
    public Button controlsButton;
    public Button backButton;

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
        if (mainPanel != null)
            mainPanel.SetActive(true);
        if (controlsPanel != null)
            controlsPanel.SetActive(false);

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    private void OnEnable()
    {
        if (startButton != null)
            startButton.onClick.AddListener(StartGame);
        if (controlsButton != null)
            controlsButton.onClick.AddListener(ShowControls);
        if (backButton != null)
            backButton.onClick.AddListener(ShowMainMenu);
    }

    private void Start()
    {
        if (startButton != null && EventSystem.current != null)
            EventSystem.current.SetSelectedGameObject(startButton.gameObject);
    }

    private void OnDisable()
    {
        if (startButton != null)
            startButton.onClick.RemoveListener(StartGame);
        if (controlsButton != null)
            controlsButton.onClick.RemoveListener(ShowControls);
        if (backButton != null)
            backButton.onClick.RemoveListener(ShowMainMenu);
    }

    private void StartGame()
    {
        if (string.IsNullOrWhiteSpace(gameplaySceneName))
        {
            Debug.LogError("MainMenuController precisa do nome da cena do jogo.", this);
            return;
        }

        SceneManager.LoadScene(gameplaySceneName, LoadSceneMode.Single);
    }

    private void ShowControls()
    {
        if (mainPanel != null)
            mainPanel.SetActive(false);
        if (controlsPanel != null)
            controlsPanel.SetActive(true);

        if (backButton != null && EventSystem.current != null)
            EventSystem.current.SetSelectedGameObject(backButton.gameObject);
    }

    private void ShowMainMenu()
    {
        if (controlsPanel != null)
            controlsPanel.SetActive(false);
        if (mainPanel != null)
            mainPanel.SetActive(true);

        if (controlsButton != null && EventSystem.current != null)
            EventSystem.current.SetSelectedGameObject(controlsButton.gameObject);
    }
}

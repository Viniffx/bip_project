using System.Collections;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class GameEndScreenController : MonoBehaviour
{
    [Header("Referências do jogador")]
    public Health playerHealth;
    public PlayerMovement playerMovement;
    public PlayerCombat playerCombat;
    public PlayerCameraController playerCameraController;

    [Header("Telas")]
    public GameObject dimBackground;
    public GameObject gameOverPanel;
    public GameObject victoryPanel;

    [Header("Botões")]
    public Button retryButton;
    public Button gameOverQuitButton;
    public Button gameOverReturnToMenuButton;
    public Button playAgainButton;
    public Button victoryQuitButton;
    public Button victoryReturnToMenuButton;

    private bool endScreenShown;
    private Health bossHealth;

    private void Awake()
    {
        ResolverReferenciasDoJogador();
        ResolverReferenciaDoChefe();
        DefinirVisibilidade(false, false);
    }

    private void OnEnable()
    {
        if (playerHealth != null)
        {
            playerHealth.OnDeath.RemoveListener(MostrarGameOver);
            playerHealth.OnDeath.AddListener(MostrarGameOver);
        }

        if (bossHealth != null)
        {
            bossHealth.OnDeath.RemoveListener(AoMorrerChefe);
            bossHealth.OnDeath.AddListener(AoMorrerChefe);
        }

        if (retryButton != null)
        {
            retryButton.onClick.RemoveListener(ReiniciarJogo);
            retryButton.onClick.AddListener(ReiniciarJogo);
        }

        if (playAgainButton != null)
        {
            playAgainButton.onClick.RemoveListener(ReiniciarJogo);
            playAgainButton.onClick.AddListener(ReiniciarJogo);
        }

        if (gameOverQuitButton != null)
        {
            gameOverQuitButton.onClick.RemoveListener(SairDoJogo);
            gameOverQuitButton.onClick.AddListener(SairDoJogo);
        }

        if (victoryQuitButton != null)
        {
            victoryQuitButton.onClick.RemoveListener(SairDoJogo);
            victoryQuitButton.onClick.AddListener(SairDoJogo);
        }

        if (gameOverReturnToMenuButton != null)
        {
            gameOverReturnToMenuButton.onClick.RemoveListener(VoltarAoInicio);
            gameOverReturnToMenuButton.onClick.AddListener(VoltarAoInicio);
        }

        if (victoryReturnToMenuButton != null)
        {
            victoryReturnToMenuButton.onClick.RemoveListener(VoltarAoInicio);
            victoryReturnToMenuButton.onClick.AddListener(VoltarAoInicio);
        }

        if (QuestFlags.BossDefeated)
            MostrarVitoria();
    }

    private void OnDisable()
    {
        if (playerHealth != null)
            playerHealth.OnDeath.RemoveListener(MostrarGameOver);
        if (bossHealth != null)
            bossHealth.OnDeath.RemoveListener(AoMorrerChefe);
        if (retryButton != null)
            retryButton.onClick.RemoveListener(ReiniciarJogo);
        if (playAgainButton != null)
            playAgainButton.onClick.RemoveListener(ReiniciarJogo);
        if (gameOverQuitButton != null)
            gameOverQuitButton.onClick.RemoveListener(SairDoJogo);
        if (victoryQuitButton != null)
            victoryQuitButton.onClick.RemoveListener(SairDoJogo);
        if (gameOverReturnToMenuButton != null)
            gameOverReturnToMenuButton.onClick.RemoveListener(VoltarAoInicio);
        if (victoryReturnToMenuButton != null)
            victoryReturnToMenuButton.onClick.RemoveListener(VoltarAoInicio);
    }

    private void MostrarGameOver()
    {
        MostrarTelaFinal(gameOverPanel, retryButton);
    }

    private void MostrarVitoria()
    {
        MostrarTelaFinal(victoryPanel, playAgainButton);
    }

    private void AoMorrerChefe()
    {
        if (QuestFlags.BossDefeated)
        {
            MostrarVitoria();
            return;
        }

        StartCoroutine(ConfirmarDerrotaDoChefe());
    }

    private IEnumerator ConfirmarDerrotaDoChefe()
    {
        yield return null;

        if (QuestFlags.BossDefeated)
            MostrarVitoria();
    }

    private void MostrarTelaFinal(GameObject panel, Button initialButton)
    {
        if (endScreenShown || panel == null)
            return;

        endScreenShown = true;
        DefinirVisibilidade(true, panel == gameOverPanel);

        if (playerMovement != null)
            playerMovement.enabled = false;
        if (playerCombat != null)
            playerCombat.enabled = false;
        if (playerCameraController != null)
            playerCameraController.enabled = false;

        Time.timeScale = 0f;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        if (initialButton != null && EventSystem.current != null)
            EventSystem.current.SetSelectedGameObject(initialButton.gameObject);
    }

    private void DefinirVisibilidade(bool showBackground, bool showGameOver)
    {
        if (dimBackground != null)
            dimBackground.SetActive(showBackground);
        if (gameOverPanel != null)
            gameOverPanel.SetActive(showBackground && showGameOver);
        if (victoryPanel != null)
            victoryPanel.SetActive(showBackground && !showGameOver);
    }

    private void ReiniciarJogo()
    {
        Time.timeScale = 1f;
        QuestFlags.ResetForNewRun();
        SceneManager.LoadScene(SceneManager.GetActiveScene().name, LoadSceneMode.Single);
    }

    private void SairDoJogo()
    {
        Time.timeScale = 1f;
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }

    private void VoltarAoInicio()
    {
        Time.timeScale = 1f;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
        SceneManager.LoadScene("MainMenu", LoadSceneMode.Single);
    }

    private void ResolverReferenciasDoJogador()
    {
        if (playerHealth == null)
        {
            GameObject player = GameObject.FindGameObjectWithTag("Player");
            if (player != null)
                playerHealth = player.GetComponent<Health>();
        }

        if (playerHealth == null)
            return;

        if (playerMovement == null)
            playerMovement = playerHealth.GetComponent<PlayerMovement>();
        if (playerCombat == null)
            playerCombat = playerHealth.GetComponent<PlayerCombat>();
        if (playerCameraController == null)
            playerCameraController = Object.FindFirstObjectByType<PlayerCameraController>();
    }

    private void ResolverReferenciaDoChefe()
    {
        BossController bossController = Object.FindFirstObjectByType<BossController>();
        if (bossController != null)
            bossHealth = bossController.health;
    }
}

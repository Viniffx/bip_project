using System;
using System.IO;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public static class GameEndScreensSetup
{
    private const string ScenePath = "Assets/Scenes/SampleScene.unity";
    private const string CanvasName = "GameEndCanvas";

    private static readonly Color BackgroundColor = new Color32(7, 17, 29, 218);
    private static readonly Color PanelColor = new Color32(13, 31, 49, 250);
    private static readonly Color AccentColor = new Color32(55, 211, 232, 255);
    private static readonly Color MainButtonColor = new Color32(16, 113, 132, 255);
    private static readonly Color SecondaryButtonColor = new Color32(21, 48, 69, 255);
    private static readonly Vector2 StandardButtonSize = new Vector2(410f, 68f);

    [MenuItem("bip_project/Telas de Fim/Criar ou Atualizar")]
    private static void CriarOuAtualizar()
    {
        if (EditorApplication.isPlayingOrWillChangePlaymode)
        {
            EditorUtility.DisplayDialog(
                "Telas de Fim",
                "Saia do Play Mode antes de configurar as telas.",
                "OK");
            return;
        }

        if (!ArquivoDeAssetExiste(ScenePath))
        {
            EditorUtility.DisplayDialog(
                "Telas de Fim",
                $"A cena de jogo não foi encontrada: {ScenePath}",
                "OK");
            return;
        }

        if (!CenasAbertasEstaoSalvas())
            return;

        Scene scene = EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);
        GameObject player = GameObject.FindGameObjectWithTag("Player");
        Health playerHealth = player != null ? player.GetComponent<Health>() : null;
        PlayerMovement playerMovement = player != null ? player.GetComponent<PlayerMovement>() : null;
        PlayerCombat playerCombat = player != null ? player.GetComponent<PlayerCombat>() : null;
        PlayerCameraController playerCamera =
            UnityEngine.Object.FindFirstObjectByType<PlayerCameraController>();

        if (player == null || playerHealth == null || playerMovement == null ||
            playerCombat == null || playerCamera == null)
        {
            EditorUtility.DisplayDialog(
                "Telas de Fim",
                "Não encontrei o Bip com Health, PlayerMovement, PlayerCombat e PlayerCameraController na cena.",
                "OK");
            return;
        }

        GameObject canvasObject = EncontrarRaiz(scene, CanvasName);
        GameEndScreenController controller = canvasObject != null
            ? canvasObject.GetComponent<GameEndScreenController>()
            : null;

        if (canvasObject == null)
        {
            controller = CriarInterface(
                playerHealth,
                playerMovement,
                playerCombat,
                playerCamera,
                out canvasObject);
        }
        else if (controller == null)
        {
            EditorUtility.DisplayDialog(
                "Telas de Fim",
                "A cena já contém GameEndCanvas, mas não possui GameEndScreenController. Nenhum objeto foi substituído.",
                "OK");
            return;
        }

        Undo.RecordObject(controller, "Ligar referências das telas de fim");
        controller.playerHealth = playerHealth;
        controller.playerMovement = playerMovement;
        controller.playerCombat = playerCombat;
        controller.playerCameraController = playerCamera;
        EditorUtility.SetDirty(controller);

        if (!AtualizarInterface(canvasObject, controller))
            return;

        GarantirEventSystem(scene);
        EditorSceneManager.MarkSceneDirty(scene);
        if (!EditorSceneManager.SaveScene(scene, ScenePath))
        {
            EditorUtility.DisplayDialog(
                "Telas de Fim",
                "Não foi possível salvar Assets/Scenes/SampleScene.unity.",
                "OK");
            return;
        }

        AssetDatabase.Refresh();
        Selection.activeGameObject = canvasObject;
        Debug.Log("Telas de Game Over e Vitória configuradas na SampleScene.");
    }

    [MenuItem("bip_project/Telas de Fim/Criar ou Atualizar", true)]
    private static bool PodeCriarOuAtualizar()
    {
        return !EditorApplication.isPlayingOrWillChangePlaymode;
    }

    private static GameEndScreenController CriarInterface(
        Health playerHealth,
        PlayerMovement playerMovement,
        PlayerCombat playerCombat,
        PlayerCameraController playerCamera,
        out GameObject canvasObject)
    {
        TMP_FontAsset font = TMP_Settings.GetFontAsset();
        if (font == null)
        {
            font = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(
                "Assets/TextMesh Pro/Resources/Fonts & Materials/LiberationSans SDF.asset");
        }

        if (font == null)
            throw new InvalidOperationException("Não foi encontrada uma fonte TMP para as telas de fim.");

        Undo.IncrementCurrentGroup();
        Undo.SetCurrentGroupName("Criar Telas de Fim");

        canvasObject = EditorUIFactory.CriarObjetoRaiz(
            CanvasName,
            typeof(RectTransform),
            typeof(Canvas),
            typeof(CanvasScaler),
            typeof(GraphicRaycaster));

        Canvas canvas = canvasObject.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 200;

        CanvasScaler scaler = canvasObject.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920f, 1080f);
        scaler.matchWidthOrHeight = 0.5f;

        GameObject background = EditorUIFactory.CriarImagem(
            "DimBackground",
            canvasObject.transform,
            BackgroundColor,
            true,
            Vector2.zero,
            Vector2.one).gameObject;
        background.SetActive(false);

        GameObject gameOverPanel = CriarPainel(canvasObject.transform, "GameOverPanel");
        CriarConteudoDaTela(
            gameOverPanel.transform,
            font,
            "FIM DE JOGO",
            "Bip foi derrotado.",
            "Tentar novamente",
            "GameOverRetryButton",
            "Sair",
            "GameOverQuitButton",
            out Button retryButton,
            out Button gameOverQuitButton);
        gameOverPanel.SetActive(false);

        GameObject victoryPanel = CriarPainel(canvasObject.transform, "VictoryPanel");
        CriarConteudoDaTela(
            victoryPanel.transform,
            font,
            "VITÓRIA",
            "Parabéns, Bip! Você derrotou o Imperador Rubro.",
            "Jogar novamente",
            "VictoryReplayButton",
            "Sair",
            "VictoryQuitButton",
            out Button playAgainButton,
            out Button victoryQuitButton);
        victoryPanel.SetActive(false);

        GameEndScreenController controller = Undo.AddComponent<GameEndScreenController>(canvasObject);
        Undo.RecordObject(controller, "Ligar referências das telas de fim");
        controller.playerHealth = playerHealth;
        controller.playerMovement = playerMovement;
        controller.playerCombat = playerCombat;
        controller.playerCameraController = playerCamera;
        controller.dimBackground = background;
        controller.gameOverPanel = gameOverPanel;
        controller.victoryPanel = victoryPanel;
        controller.retryButton = retryButton;
        controller.gameOverQuitButton = gameOverQuitButton;
        controller.playAgainButton = playAgainButton;
        controller.victoryQuitButton = victoryQuitButton;
        EditorUtility.SetDirty(controller);

        return controller;
    }

    private static void CriarConteudoDaTela(
        Transform parent,
        TMP_FontAsset font,
        string title,
        string subtitle,
        string primaryLabel,
        string primaryName,
        string secondaryLabel,
        string secondaryName,
        out Button primaryButton,
        out Button secondaryButton)
    {
        EditorUIFactory.CriarTexto("Title", parent, font, title, 54f, AccentColor,
            TextAlignmentOptions.Center, FontStyles.Bold, new Vector2(0f, 148f), new Vector2(660f, 82f));
        EditorUIFactory.CriarTexto("Subtitle", parent, font, subtitle, 21f, Color.white,
            TextAlignmentOptions.Center, FontStyles.Normal, new Vector2(0f, 72f), new Vector2(660f, 48f));
        EditorUIFactory.CriarImagem("TitleAccent", parent, AccentColor, false,
            new Vector2(0f, 25f), new Vector2(96f, 4f));

        primaryButton = EditorUIFactory.CriarBotao(parent, primaryName, primaryLabel, font,
            MainButtonColor, AccentColor, new Vector2(0f, -72f), new Vector2(410f, 68f), 22f);
        secondaryButton = EditorUIFactory.CriarBotao(parent, secondaryName, secondaryLabel, font,
            SecondaryButtonColor, AccentColor, new Vector2(0f, -158f), StandardButtonSize, 22f);
    }

    private static bool AtualizarInterface(
        GameObject canvasObject,
        GameEndScreenController controller)
    {
        TMP_FontAsset font = TMP_Settings.GetFontAsset();
        if (font == null)
        {
            font = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(
                "Assets/TextMesh Pro/Resources/Fonts & Materials/LiberationSans SDF.asset");
        }

        if (font == null)
        {
            EditorUtility.DisplayDialog(
                "Telas de Fim",
                "Não foi encontrada uma fonte TMP para as telas de fim.",
                "OK");
            return false;
        }

        GameObject gameOverPanel = EncontrarPainel(
            canvasObject, controller.gameOverPanel, "GameOverPanel");
        GameObject victoryPanel = EncontrarPainel(
            canvasObject, controller.victoryPanel, "VictoryPanel");

        if (gameOverPanel == null || victoryPanel == null)
        {
            EditorUtility.DisplayDialog(
                "Telas de Fim",
                "Não encontrei os painéis de Vitória e Derrota para atualizá-los.",
                "OK");
            return false;
        }

        AjustarPainel(gameOverPanel);
        AjustarPainel(victoryPanel);

        Button retryButton = EncontrarBotao(gameOverPanel, controller.retryButton, "GameOverRetryButton");
        Button gameOverQuitButton = EncontrarBotao(
            gameOverPanel, controller.gameOverQuitButton, "GameOverQuitButton");
        Button playAgainButton = EncontrarBotao(
            victoryPanel, controller.playAgainButton, "VictoryReplayButton");
        Button victoryQuitButton = EncontrarBotao(
            victoryPanel, controller.victoryQuitButton, "VictoryQuitButton");

        if (retryButton == null || gameOverQuitButton == null ||
            playAgainButton == null || victoryQuitButton == null)
        {
            EditorUtility.DisplayDialog(
                "Telas de Fim",
                "Não encontrei todos os botões atuais. Nenhum botão novo foi ligado.",
                "OK");
            return false;
        }

        Button gameOverReturnButton = GarantirBotaoDeRetorno(
            gameOverPanel.transform, "GameOverReturnToMenuButton", font);
        Button victoryReturnButton = GarantirBotaoDeRetorno(
            victoryPanel.transform, "VictoryReturnToMenuButton", font);

        ConfigurarBotao(retryButton, -72f);
        ConfigurarBotao(gameOverReturnButton, -158f);
        ConfigurarBotao(gameOverQuitButton, -244f);
        ConfigurarBotao(playAgainButton, -72f);
        ConfigurarBotao(victoryReturnButton, -158f);
        ConfigurarBotao(victoryQuitButton, -244f);

        Undo.RecordObject(controller, "Ligar botoes de retorno ao menu");
        controller.gameOverPanel = gameOverPanel;
        controller.victoryPanel = victoryPanel;
        controller.retryButton = retryButton;
        controller.gameOverReturnToMenuButton = gameOverReturnButton;
        controller.gameOverQuitButton = gameOverQuitButton;
        controller.playAgainButton = playAgainButton;
        controller.victoryReturnToMenuButton = victoryReturnButton;
        controller.victoryQuitButton = victoryQuitButton;
        EditorUtility.SetDirty(controller);
        return true;
    }

    private static GameObject EncontrarPainel(
        GameObject canvasObject,
        GameObject reference,
        string objectName)
    {
        if (reference != null)
            return reference;

        Transform panel = canvasObject.transform.Find(objectName);
        return panel != null ? panel.gameObject : null;
    }

    private static Button EncontrarBotao(GameObject panel, Button reference, string objectName)
    {
        if (reference != null)
            return reference;

        Transform button = panel.transform.Find(objectName);
        return button != null ? button.GetComponent<Button>() : null;
    }

    private static void AjustarPainel(GameObject panel)
    {
        RectTransform rect = panel.GetComponent<RectTransform>();
        if (rect == null)
            return;

        Undo.RecordObject(rect, "Ajustar painel de fim de jogo");
        rect.localScale = Vector3.one;
        EditorUIFactory.DefinirRectCentral(rect, Vector2.zero, new Vector2(760f, 600f));
        EditorUtility.SetDirty(rect);
    }

    private static Button GarantirBotaoDeRetorno(
        Transform parent,
        string objectName,
        TMP_FontAsset font)
    {
        Transform existing = parent.Find(objectName);
        Button button = existing != null ? existing.GetComponent<Button>() : null;
        if (button == null && existing == null)
        {
            button = EditorUIFactory.CriarBotao(
                parent,
                objectName,
                "Voltar ao início",
                font,
                SecondaryButtonColor,
                AccentColor,
                new Vector2(0f, -158f),
                StandardButtonSize,
                22f);
        }
        else if (button == null)
        {
            button = Undo.AddComponent<Button>(existing.gameObject);
        }

        TMP_Text label = button.GetComponentInChildren<TMP_Text>(true);
        if (label != null)
        {
            Undo.RecordObject(label, "Atualizar rotulo do botao de retorno");
            label.text = "Voltar ao início";
            label.textWrappingMode = TextWrappingModes.NoWrap;
            EditorUtility.SetDirty(label);
        }

        EditorUtility.SetDirty(button);
        return button;
    }

    private static void ConfigurarBotao(Button button, float verticalPosition)
    {
        Undo.RecordObject(button, "Configurar botao da tela de fim");
        Undo.RecordObject(button.transform, "Ajustar posicao do botao da tela de fim");
        RectTransform rect = button.GetComponent<RectTransform>();
        rect.localScale = Vector3.one;
        EditorUIFactory.DefinirRectCentral(
            rect,
            new Vector2(0f, verticalPosition),
            StandardButtonSize);
        button.navigation = new Navigation { mode = Navigation.Mode.Automatic };
        EditorUtility.SetDirty(button);
    }

    private static GameObject CriarPainel(Transform parent, string name)
    {
        GameObject panel = EditorUIFactory.CriarObjetoUI(name, parent, typeof(Image));
        RectTransform rect = panel.GetComponent<RectTransform>();
        EditorUIFactory.DefinirRectCentral(rect, Vector2.zero, new Vector2(760f, 600f));

        Image image = panel.GetComponent<Image>();
        image.color = PanelColor;
        image.raycastTarget = false;

        Outline outline = Undo.AddComponent<Outline>(panel);
        outline.effectColor = new Color32(33, 70, 91, 210);
        outline.effectDistance = new Vector2(1f, -1f);
        return panel;
    }

    private static void GarantirEventSystem(Scene scene)
    {
        EventSystem eventSystem = null;
        foreach (GameObject root in scene.GetRootGameObjects())
        {
            eventSystem = root.GetComponentInChildren<EventSystem>(true);
            if (eventSystem != null)
                break;
        }

        if (eventSystem == null)
        {
            GameObject eventSystemObject = new GameObject("EventSystem");
            Undo.RegisterCreatedObjectUndo(eventSystemObject, "Criar EventSystem das telas de fim");
            eventSystem = Undo.AddComponent<EventSystem>(eventSystemObject);
        }

        if (!eventSystem.enabled)
        {
            Undo.RecordObject(eventSystem, "Ativar EventSystem das telas de fim");
            eventSystem.enabled = true;
        }

        if (eventSystem.GetComponent<InputSystemUIInputModule>() == null &&
            eventSystem.GetComponents<BaseInputModule>().Length == 0)
        {
            Undo.AddComponent<InputSystemUIInputModule>(eventSystem.gameObject);
        }
    }

    private static GameObject EncontrarRaiz(Scene scene, string name)
    {
        foreach (GameObject root in scene.GetRootGameObjects())
        {
            if (root.name == name)
                return root;
        }

        return null;
    }

    private static bool CenasAbertasEstaoSalvas()
    {
        for (int i = 0; i < SceneManager.sceneCount; i++)
        {
            Scene scene = SceneManager.GetSceneAt(i);
            if (!scene.isDirty)
                continue;

            EditorUtility.DisplayDialog(
                "Telas de Fim",
                $"A cena '{scene.name}' tem alterações não salvas. Salve-a e execute o comando novamente.",
                "OK");
            return false;
        }

        return true;
    }

    private static bool ArquivoDeAssetExiste(string assetPath)
    {
        string absolutePath = Path.GetFullPath(Path.Combine(Application.dataPath, "..", assetPath));
        return File.Exists(absolutePath);
    }
}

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

        canvasObject = CriarObjetoRaiz(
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

        GameObject background = CriarImagem(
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
        CriarTexto("Title", parent, font, title, 54f, AccentColor,
            TextAlignmentOptions.Center, FontStyles.Bold, new Vector2(0f, 148f), new Vector2(660f, 82f));
        CriarTexto("Subtitle", parent, font, subtitle, 21f, Color.white,
            TextAlignmentOptions.Center, FontStyles.Normal, new Vector2(0f, 72f), new Vector2(660f, 48f));
        CriarImagem("TitleAccent", parent, AccentColor, false,
            new Vector2(0f, 25f), new Vector2(96f, 4f));

        primaryButton = CriarBotao(parent, primaryName, primaryLabel, font,
            MainButtonColor, new Vector2(0f, -72f), new Vector2(410f, 68f));
        secondaryButton = CriarBotao(parent, secondaryName, secondaryLabel, font,
            SecondaryButtonColor, new Vector2(0f, -158f), new Vector2(410f, 68f));
    }

    private static GameObject CriarPainel(Transform parent, string name)
    {
        GameObject panel = CriarObjetoUI(name, parent, typeof(Image));
        RectTransform rect = panel.GetComponent<RectTransform>();
        DefinirRectCentral(rect, Vector2.zero, new Vector2(760f, 520f));

        Image image = panel.GetComponent<Image>();
        image.color = PanelColor;
        image.raycastTarget = false;

        Outline outline = Undo.AddComponent<Outline>(panel);
        outline.effectColor = new Color32(33, 70, 91, 210);
        outline.effectDistance = new Vector2(1f, -1f);
        return panel;
    }

    private static Button CriarBotao(
        Transform parent,
        string name,
        string label,
        TMP_FontAsset font,
        Color color,
        Vector2 position,
        Vector2 size)
    {
        GameObject buttonObject = CriarObjetoUI(name, parent, typeof(Image), typeof(Button));
        RectTransform buttonRect = buttonObject.GetComponent<RectTransform>();
        DefinirRectCentral(buttonRect, position, size);

        Image image = buttonObject.GetComponent<Image>();
        image.color = color;

        Button button = buttonObject.GetComponent<Button>();
        button.targetGraphic = image;
        button.navigation = new Navigation { mode = Navigation.Mode.Automatic };

        ColorBlock colors = button.colors;
        colors.normalColor = color;
        colors.highlightedColor = Color.Lerp(color, AccentColor, 0.22f);
        colors.selectedColor = colors.highlightedColor;
        colors.pressedColor = Color.Lerp(color, Color.black, 0.25f);
        colors.disabledColor = new Color(color.r, color.g, color.b, 0.45f);
        colors.colorMultiplier = 1f;
        button.colors = colors;

        TextMeshProUGUI text = CriarTexto(label, buttonObject.transform, font, label, 22f,
            Color.white, TextAlignmentOptions.Center, FontStyles.Bold, Vector2.zero, Vector2.zero);
        text.rectTransform.anchorMin = Vector2.zero;
        text.rectTransform.anchorMax = Vector2.one;
        text.rectTransform.offsetMin = new Vector2(12f, 0f);
        text.rectTransform.offsetMax = new Vector2(-12f, 0f);
        return button;
    }

    private static TextMeshProUGUI CriarTexto(
        string objectName,
        Transform parent,
        TMP_FontAsset font,
        string content,
        float fontSize,
        Color color,
        TextAlignmentOptions alignment,
        FontStyles style,
        Vector2 position,
        Vector2 size)
    {
        GameObject textObject = CriarObjetoUI(
            objectName,
            parent,
            typeof(CanvasRenderer),
            typeof(TextMeshProUGUI));
        RectTransform rect = textObject.GetComponent<RectTransform>();
        DefinirRectCentral(rect, position, size);

        TextMeshProUGUI text = textObject.GetComponent<TextMeshProUGUI>();
        text.font = font;
        text.text = content;
        text.fontSize = fontSize;
        text.color = color;
        text.alignment = alignment;
        text.fontStyle = style;
        text.textWrappingMode = TextWrappingModes.NoWrap;
        text.raycastTarget = false;
        return text;
    }

    private static Image CriarImagem(
        string name,
        Transform parent,
        Color color,
        bool stretch,
        Vector2 position,
        Vector2 size)
    {
        GameObject imageObject = CriarObjetoUI(name, parent, typeof(Image));
        RectTransform rect = imageObject.GetComponent<RectTransform>();
        if (stretch)
        {
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.offsetMin = Vector2.zero;
            rect.offsetMax = Vector2.zero;
        }
        else
        {
            DefinirRectCentral(rect, position, size);
        }

        Image image = imageObject.GetComponent<Image>();
        image.color = color;
        image.raycastTarget = false;
        return image;
    }

    private static GameObject CriarObjetoUI(string name, Transform parent, params Type[] components)
    {
        Type[] types = new Type[components.Length + 1];
        types[0] = typeof(RectTransform);
        Array.Copy(components, 0, types, 1, components.Length);

        GameObject child = new GameObject(name, types);
        Undo.RegisterCreatedObjectUndo(child, "Criar " + name);
        Undo.SetTransformParent(child.transform, parent, "Organizar " + name);
        return child;
    }

    private static GameObject CriarObjetoRaiz(string name, params Type[] components)
    {
        GameObject root = new GameObject(name, components);
        Undo.RegisterCreatedObjectUndo(root, "Criar " + name);
        return root;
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

    private static void DefinirRectCentral(RectTransform rect, Vector2 position, Vector2 size)
    {
        rect.anchorMin = new Vector2(0.5f, 0.5f);
        rect.anchorMax = new Vector2(0.5f, 0.5f);
        rect.pivot = new Vector2(0.5f, 0.5f);
        rect.anchoredPosition = position;
        rect.sizeDelta = size;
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

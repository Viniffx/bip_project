using System;
using System.Collections.Generic;
using System.IO;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public static class MainMenuSetup
{
    private const string MenuScenePath = "Assets/Scenes/MainMenu.unity";
    private const string GameplayScenePath = "Assets/Scenes/SampleScene.unity";
    private const string MenuCanvasName = "MainMenuCanvas";

    private static readonly Color BackgroundColor = new Color32(7, 17, 29, 255);
    private static readonly Color PanelColor = new Color32(13, 31, 49, 248);
    private static readonly Color RowColor = new Color32(18, 41, 61, 245);
    private static readonly Color AccentColor = new Color32(55, 211, 232, 255);
    private static readonly Color MainButtonColor = new Color32(16, 113, 132, 255);
    private static readonly Color SecondaryButtonColor = new Color32(21, 48, 69, 255);

    [MenuItem("bip_project/Tela Inicial/Criar ou Atualizar Cena")]
    private static void CriarOuAtualizarCena()
    {
        if (EditorApplication.isPlayingOrWillChangePlaymode)
        {
            EditorUtility.DisplayDialog(
                "Tela Inicial",
                "Saia do Play Mode antes de configurar a tela inicial.",
                "OK");
            return;
        }

        if (!ArquivoDeAssetExiste(GameplayScenePath))
        {
            EditorUtility.DisplayDialog(
                "Tela Inicial",
                $"A cena de jogo não foi encontrada: {GameplayScenePath}",
                "OK");
            return;
        }

        if (!CenasAbertasEstaoSalvas())
            return;

        Scene menuScene = ArquivoDeAssetExiste(MenuScenePath)
            ? EditorSceneManager.OpenScene(MenuScenePath, OpenSceneMode.Single)
            : EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

        GameObject canvasObject = EncontrarRaiz(menuScene, MenuCanvasName);
        MainMenuController controller = canvasObject != null
            ? canvasObject.GetComponent<MainMenuController>()
            : null;

        if (canvasObject == null)
        {
            if (menuScene.rootCount > 0)
            {
                EditorUtility.DisplayDialog(
                    "Tela Inicial",
                    "A cena MainMenu já contém objetos. Para preservar o conteúdo, a configuração foi cancelada.",
                    "OK");
                return;
            }

            controller = CriarInterface(menuScene, out canvasObject);
        }
        else if (controller == null)
        {
            EditorUtility.DisplayDialog(
                "Tela Inicial",
                "A cena já contém MainMenuCanvas, mas não possui MainMenuController. Nenhum objeto foi substituído.",
                "OK");
            return;
        }

        GarantirCameraDeMenu(menuScene);
        EditorSceneManager.MarkSceneDirty(menuScene);
        if (!EditorSceneManager.SaveScene(menuScene, MenuScenePath))
        {
            EditorUtility.DisplayDialog(
                "Tela Inicial",
                "Não foi possível salvar Assets/Scenes/MainMenu.unity.",
                "OK");
            return;
        }

        ConfigurarCenasDeBuild();
        AssetDatabase.Refresh();

        Selection.activeGameObject = canvasObject;
        Debug.Log("Tela inicial configurada. MainMenu foi definida como primeira cena de Build Settings.");
    }

    [MenuItem("bip_project/Tela Inicial/Criar ou Atualizar Cena", true)]
    private static bool PodeCriarOuAtualizarCena()
    {
        return !EditorApplication.isPlayingOrWillChangePlaymode;
    }

    private static bool CenasAbertasEstaoSalvas()
    {
        for (int i = 0; i < SceneManager.sceneCount; i++)
        {
            Scene scene = SceneManager.GetSceneAt(i);
            if (!scene.isDirty)
                continue;

            EditorUtility.DisplayDialog(
                "Tela Inicial",
                $"A cena '{scene.name}' tem alterações não salvas. Salve-a e execute o comando novamente.",
                "OK");
            return false;
        }

        return true;
    }

    private static MainMenuController CriarInterface(Scene scene, out GameObject canvasObject)
    {
        TMP_FontAsset font = TMP_Settings.GetFontAsset();
        if (font == null)
            font = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(
                "Assets/TextMesh Pro/Resources/Fonts & Materials/LiberationSans SDF.asset");

        if (font == null)
            throw new InvalidOperationException("Não foi encontrada uma fonte TMP para a tela inicial.");

        Undo.IncrementCurrentGroup();
        Undo.SetCurrentGroupName("Criar Tela Inicial");

        canvasObject = CriarObjetoRaiz(
            MenuCanvasName,
            typeof(RectTransform),
            typeof(Canvas),
            typeof(CanvasScaler),
            typeof(GraphicRaycaster));

        Canvas canvas = canvasObject.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;

        CanvasScaler scaler = canvasObject.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920f, 1080f);
        scaler.matchWidthOrHeight = 0.5f;

        CriarImagem("Background", canvasObject.transform, BackgroundColor, true, Vector2.zero, Vector2.one);

        GameObject mainPanel = CriarPainel(canvasObject.transform, "MainMenuPanel", new Vector2(700f, 680f));
        CriarTexto("Title", mainPanel.transform, font, "BIP", 88f, AccentColor,
            TextAlignmentOptions.Center, FontStyles.Bold, new Vector2(0f, 225f), new Vector2(600f, 110f));
        CriarTexto("Subtitle", mainPanel.transform, font, "AVENTURA DE AÇÃO", 18f, Color.white,
            TextAlignmentOptions.Center, FontStyles.Normal, new Vector2(0f, 160f), new Vector2(580f, 36f));
        CriarImagem("TitleAccent", mainPanel.transform, AccentColor, false,
            new Vector2(0f, 115f), new Vector2(96f, 4f));

        Button startButton = CriarBotao(mainPanel.transform, "StartButton", "Iniciar Jogo",
            font, MainButtonColor, new Vector2(0f, 12f), new Vector2(410f, 76f));
        Button controlsButton = CriarBotao(mainPanel.transform, "ControlsButton", "Controles",
            font, SecondaryButtonColor, new Vector2(0f, -88f), new Vector2(410f, 76f));

        GameObject controlsPanel = CriarPainel(canvasObject.transform, "ControlsPanel", new Vector2(1020f, 850f));
        CriarTexto("ControlsTitle", controlsPanel.transform, font, "CONTROLES", 42f, AccentColor,
            TextAlignmentOptions.Center, FontStyles.Bold, new Vector2(0f, 345f), new Vector2(900f, 58f));
        CriarTexto("ControlsSubtitle", controlsPanel.transform, font, "AÇÕES DO BIP", 17f, Color.white,
            TextAlignmentOptions.Center, FontStyles.Normal, new Vector2(0f, 295f), new Vector2(900f, 32f));

        string[,] rows =
        {
            { "Movimento", "WASD / Setas / Analógico esquerdo" },
            { "Câmera e direção do Bip", "Mouse / Analógico direito" },
            { "Pular", "Espaço / Botão sul" },
            { "Interagir e avançar diálogo", "E / Botão norte" },
            { "Ataque corpo a corpo", "Clique esquerdo / Enter" },
            { "Pulso de Luz", "Q / Clique direito (após falar com Lumen)" },
            { "Cursor", "Esc libera / Clique captura" }
        };

        for (int i = 0; i < rows.GetLength(0); i++)
        {
            float y = 205f - i * 66f;
            CriarLinhaDeControle(controlsPanel.transform, font, rows[i, 0], rows[i, 1], y);
        }

        Button backButton = CriarBotao(controlsPanel.transform, "BackButton", "Voltar",
            font, SecondaryButtonColor, new Vector2(0f, -350f), new Vector2(300f, 68f));
        controlsPanel.SetActive(false);

        MainMenuController controller = Undo.AddComponent<MainMenuController>(canvasObject);
        Undo.RecordObject(controller, "Ligar controles da Tela Inicial");
        controller.mainPanel = mainPanel;
        controller.controlsPanel = controlsPanel;
        controller.startButton = startButton;
        controller.controlsButton = controlsButton;
        controller.backButton = backButton;
        controller.gameplaySceneName = "SampleScene";
        EditorUtility.SetDirty(controller);

        CriarEventSystem();
        EditorSceneManager.MarkSceneDirty(scene);
        return controller;
    }

    private static void GarantirCameraDeMenu(Scene scene)
    {
        Camera menuCamera = null;
        foreach (GameObject root in scene.GetRootGameObjects())
        {
            Camera[] cameras = root.GetComponentsInChildren<Camera>(true);
            foreach (Camera camera in cameras)
            {
                if (camera.gameObject.activeInHierarchy)
                {
                    menuCamera = camera;
                    break;
                }
            }

            if (menuCamera != null)
                break;
        }

        if (menuCamera == null)
        {
            GameObject cameraObject = new GameObject("Menu Camera", typeof(Camera));
            Undo.RegisterCreatedObjectUndo(cameraObject, "Criar câmera da Tela Inicial");
            menuCamera = cameraObject.GetComponent<Camera>();
            menuCamera.transform.position = new Vector3(0f, 0f, -10f);
            menuCamera.transform.rotation = Quaternion.identity;
        }
        else if (!menuCamera.enabled)
        {
            Undo.RecordObject(menuCamera, "Ativar câmera da Tela Inicial");
            menuCamera.enabled = true;
        }

        Undo.RecordObject(menuCamera.gameObject, "Configurar objeto da câmera da Tela Inicial");
        Undo.RecordObject(menuCamera, "Configurar câmera da Tela Inicial");
        menuCamera.gameObject.tag = "MainCamera";
        menuCamera.targetDisplay = 0;
        menuCamera.clearFlags = CameraClearFlags.SolidColor;
        menuCamera.backgroundColor = BackgroundColor;
        EditorUtility.SetDirty(menuCamera);
    }

    private static GameObject CriarPainel(Transform parent, string name, Vector2 size)
    {
        GameObject panel = CriarObjetoUI(name, parent, typeof(Image));
        RectTransform rect = panel.GetComponent<RectTransform>();
        DefinirRectCentral(rect, Vector2.zero, size);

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

        TextMeshProUGUI text = CriarTexto(label, buttonObject.transform, font, label, 24f, Color.white,
            TextAlignmentOptions.Center, FontStyles.Bold, Vector2.zero, Vector2.zero);
        RectTransform textRect = text.rectTransform;
        textRect.anchorMin = Vector2.zero;
        textRect.anchorMax = Vector2.one;
        textRect.offsetMin = new Vector2(12f, 0f);
        textRect.offsetMax = new Vector2(-12f, 0f);
        return button;
    }

    private static void CriarLinhaDeControle(
        Transform parent,
        TMP_FontAsset font,
        string action,
        string binding,
        float y)
    {
        GameObject row = CriarObjetoUI("ControlRow_" + action, parent, typeof(Image));
        RectTransform rowRect = row.GetComponent<RectTransform>();
        DefinirRectCentral(rowRect, new Vector2(0f, y), new Vector2(880f, 56f));

        Image image = row.GetComponent<Image>();
        image.color = RowColor;
        image.raycastTarget = false;

        TextMeshProUGUI actionText = CriarTexto("Action", row.transform, font, action, 18f, AccentColor,
            TextAlignmentOptions.MidlineLeft, FontStyles.Bold, Vector2.zero, Vector2.zero);
        actionText.rectTransform.anchorMin = new Vector2(0f, 0f);
        actionText.rectTransform.anchorMax = new Vector2(0.43f, 1f);
        actionText.rectTransform.offsetMin = new Vector2(20f, 0f);
        actionText.rectTransform.offsetMax = Vector2.zero;

        TextMeshProUGUI bindingText = CriarTexto("Binding", row.transform, font, binding, 17f, Color.white,
            TextAlignmentOptions.MidlineRight, FontStyles.Normal, Vector2.zero, Vector2.zero);
        bindingText.rectTransform.anchorMin = new Vector2(0.43f, 0f);
        bindingText.rectTransform.anchorMax = new Vector2(1f, 1f);
        bindingText.rectTransform.offsetMin = new Vector2(8f, 0f);
        bindingText.rectTransform.offsetMax = new Vector2(-20f, 0f);
        bindingText.textWrappingMode = TextWrappingModes.NoWrap;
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

    private static void CriarEventSystem()
    {
        GameObject eventSystemObject = new GameObject("EventSystem");
        Undo.RegisterCreatedObjectUndo(eventSystemObject, "Criar EventSystem da Tela Inicial");

        EventSystem eventSystem = Undo.AddComponent<EventSystem>(eventSystemObject);
        Undo.RecordObject(eventSystem, "Configurar EventSystem da Tela Inicial");
        eventSystem.sendNavigationEvents = true;

        Undo.AddComponent<InputSystemUIInputModule>(eventSystemObject);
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

    private static bool ArquivoDeAssetExiste(string assetPath)
    {
        string absolutePath = Path.GetFullPath(Path.Combine(Application.dataPath, "..", assetPath));
        return File.Exists(absolutePath);
    }

    private static void ConfigurarCenasDeBuild()
    {
        List<EditorBuildSettingsScene> scenes = new List<EditorBuildSettingsScene>(EditorBuildSettings.scenes);
        int menuIndex = scenes.FindIndex(scene => scene.path == MenuScenePath);
        EditorBuildSettingsScene menuScene = menuIndex >= 0
            ? scenes[menuIndex]
            : new EditorBuildSettingsScene(MenuScenePath, true);

        if (menuIndex >= 0)
            scenes.RemoveAt(menuIndex);
        menuScene.enabled = true;
        scenes.Insert(0, menuScene);

        int gameplayIndex = scenes.FindIndex(scene => scene.path == GameplayScenePath);
        if (gameplayIndex >= 0)
        {
            scenes[gameplayIndex].enabled = true;
        }
        else
        {
            scenes.Add(new EditorBuildSettingsScene(GameplayScenePath, true));
        }

        EditorBuildSettings.scenes = scenes.ToArray();
    }
}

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
    private const string CreditsDataPath = "Assets/_Project/Data/Credits.asset";
    private const string MenuCanvasName = "MainMenuCanvas";

    private static readonly Color BackgroundColor = new Color32(7, 17, 29, 255);
    private static readonly Color PanelColor = new Color32(13, 31, 49, 248);
    private static readonly Color RowColor = new Color32(18, 41, 61, 245);
    private static readonly Color AccentColor = new Color32(55, 211, 232, 255);
    private static readonly Color MainButtonColor = new Color32(16, 113, 132, 255);
    private static readonly Color SecondaryButtonColor = new Color32(21, 48, 69, 255);
    private static readonly Vector2 StandardButtonSize = new Vector2(430f, 68f);

    [MenuItem("bip_project/Tela Inicial/Criar ou Atualizar Cena")]
    internal static void CriarOuAtualizarCena()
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

        CreditsData creditsData = GarantirCreditsDataAsset();
        if (creditsData == null)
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

        if (!AtualizarInterface(menuScene, canvasObject, controller, creditsData))
            return;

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
        Debug.Log("Tela inicial atualizada. MainMenu foi definida como primeira cena de Build Settings.");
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

    private static CreditsData GarantirCreditsDataAsset()
    {
        CreditsData creditsData = AssetDatabase.LoadAssetAtPath<CreditsData>(CreditsDataPath);
        if (creditsData == null)
        {
            if (AssetDatabase.LoadMainAssetAtPath(CreditsDataPath) != null)
            {
                EditorUtility.DisplayDialog(
                    "Creditos",
                    $"Já existe um asset incompatível no caminho {CreditsDataPath}.",
                    "OK");
                return null;
            }

            if (!AssetDatabase.IsValidFolder("Assets/_Project/Data"))
                AssetDatabase.CreateFolder("Assets/_Project", "Data");

            creditsData = ScriptableObject.CreateInstance<CreditsData>();
            creditsData.sections = CriarSecoesDeCreditosPadrao();
            AssetDatabase.CreateAsset(creditsData, CreditsDataPath);
            AssetDatabase.SaveAssets();
            return creditsData;
        }

        if (creditsData.sections == null)
            creditsData.sections = new List<CreditsData.Section>();

        if (creditsData.sections.Count == 0)
        {
            creditsData.sections = CriarSecoesDeCreditosPadrao();
            EditorUtility.SetDirty(creditsData);
            AssetDatabase.SaveAssets();
        }

        return creditsData;
    }

    private static List<CreditsData.Section> CriarSecoesDeCreditosPadrao()
    {
        return new List<CreditsData.Section>
        {
            new CreditsData.Section
            {
                title = "Direção e game design",
                lines = new List<string> { "Eduardo Seiji" }
            },
            new CreditsData.Section
            {
                title = "Desenvolvido por",
                lines = new List<string> { "Vinicius Ribeiro" }
            },
            new CreditsData.Section
            {
                title = "Curso",
                lines = new List<string> { "IA no Desenvolvimento de Jogos Digitais" }
            },
            new CreditsData.Section
            {
                title = "Arte e personagens",
                lines = new List<string> { "Eduardo Seiji" }
            },
            new CreditsData.Section
            {
                title = "Ferramentas",
                lines = new List<string> { "Unity 6, VS Code, Claude, Gemini e ChatGPT" }
            },
            new CreditsData.Section
            {
                title = "Agradecimentos",
                lines = new List<string> { "Matheus Lima e Nicoly Santos" }
            }
        };
    }

    private static MainMenuController CriarInterface(Scene scene, out GameObject canvasObject)
    {
        Undo.IncrementCurrentGroup();
        Undo.SetCurrentGroupName("Criar Tela Inicial");

        canvasObject = EditorUIFactory.CriarObjetoRaiz(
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

        EditorUIFactory.CriarImagem(
            "Background", canvasObject.transform, BackgroundColor, true, Vector2.zero, Vector2.one);

        MainMenuController controller = Undo.AddComponent<MainMenuController>(canvasObject);
        Undo.RecordObject(controller, "Configurar controlador da Tela Inicial");
        controller.gameplaySceneName = "SampleScene";
        EditorUtility.SetDirty(controller);

        EditorSceneManager.MarkSceneDirty(scene);
        return controller;
    }

    private static bool AtualizarInterface(
        Scene scene,
        GameObject canvasObject,
        MainMenuController controller,
        CreditsData creditsData)
    {
        TMP_FontAsset font = TMP_Settings.GetFontAsset();
        if (font == null)
            font = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(
                "Assets/TextMesh Pro/Resources/Fonts & Materials/LiberationSans SDF.asset");

        if (font == null)
        {
            EditorUtility.DisplayDialog(
                "Tela Inicial",
                "Não foi encontrada uma fonte TMP para a tela inicial.",
                "OK");
            return false;
        }

        Canvas canvas = canvasObject.GetComponent<Canvas>();
        if (canvas == null)
            canvas = Undo.AddComponent<Canvas>(canvasObject);
        Undo.RecordObject(canvas, "Configurar Canvas da Tela Inicial");
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;

        CanvasScaler scaler = canvasObject.GetComponent<CanvasScaler>();
        if (scaler == null)
            scaler = Undo.AddComponent<CanvasScaler>(canvasObject);
        Undo.RecordObject(scaler, "Configurar escala da Tela Inicial");
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920f, 1080f);
        scaler.matchWidthOrHeight = 0.5f;

        if (canvasObject.GetComponent<GraphicRaycaster>() == null)
            Undo.AddComponent<GraphicRaycaster>(canvasObject);

        GameObject mainPanel = EncontrarPainel(
            canvasObject,
            controller.mainPanel,
            "MainMenuPanel",
            new Vector2(1000f, 700f));

        AjustarPainel(mainPanel, new Vector2(1000f, 700f));
        GarantirTexto(mainPanel.transform, "Title", font, "BIP: A Última Centelha", 66f,
            AccentColor, TextAlignmentOptions.Center, FontStyles.Bold,
            new Vector2(0f, 238f), new Vector2(940f, 100f));
        GarantirTexto(mainPanel.transform, "Subtitle", font, "beta 0.9", 20f,
            Color.white, TextAlignmentOptions.Center, FontStyles.Normal,
            new Vector2(0f, 174f), new Vector2(900f, 38f));
        GarantirImagem(mainPanel.transform, "TitleAccent", AccentColor,
            new Vector2(0f, 138f), new Vector2(96f, 4f));

        Button startButton = GarantirBotao(mainPanel.transform, "StartButton", "Iniciar",
            font, MainButtonColor, new Vector2(0f, 48f), StandardButtonSize);
        Button controlsButton = GarantirBotao(mainPanel.transform, "ControlsButton", "Controles",
            font, SecondaryButtonColor, new Vector2(0f, -40f), StandardButtonSize);
        Button creditsButton = GarantirBotao(mainPanel.transform, "CreditsButton", "Créditos",
            font, SecondaryButtonColor, new Vector2(0f, -128f), StandardButtonSize);
        Button quitButton = GarantirBotao(mainPanel.transform, "QuitButton", "Sair",
            font, SecondaryButtonColor, new Vector2(0f, -216f), StandardButtonSize);

        GameObject controlsPanel = EncontrarPainel(
            canvasObject,
            controller.controlsPanel,
            "ControlsPanel",
            new Vector2(1020f, 850f));
        AjustarPainel(controlsPanel, new Vector2(1020f, 850f));
        if (controlsPanel.transform.childCount == 0)
            CriarConteudoControles(controlsPanel.transform, font);
        Button backButton = GarantirBotao(controlsPanel.transform, "BackButton", "Voltar", font,
            SecondaryButtonColor, new Vector2(0f, -350f), StandardButtonSize);

        GameObject creditsPanel = EncontrarPainel(
            canvasObject,
            controller.creditsPanel,
            "CreditsPanel",
            new Vector2(760f, 600f));
        AjustarPainel(creditsPanel, new Vector2(760f, 600f));
        GarantirTexto(creditsPanel.transform, "CreditsTitle", font, "CRÉDITOS", 42f,
            AccentColor, TextAlignmentOptions.Center, FontStyles.Bold,
            new Vector2(0f, 225f), new Vector2(680f, 62f));

        Transform legacyCreditsText = creditsPanel.transform.Find("CreditsContent");
        if (legacyCreditsText != null && legacyCreditsText.gameObject.activeSelf)
        {
            Undo.RecordObject(legacyCreditsText.gameObject, "Ocultar texto antigo de creditos");
            legacyCreditsText.gameObject.SetActive(false);
        }

        TextMeshProUGUI creditsText;
        ScrollRect creditsScrollRect = GarantirCreditsScrollView(
            creditsPanel.transform, font, out creditsText);
        Button closeCreditsButton = GarantirBotao(creditsPanel.transform,
            "CloseCreditsButton", "Voltar", font, SecondaryButtonColor,
            new Vector2(0f, -220f), StandardButtonSize);

        CreditsPanel creditsPanelController = creditsPanel.GetComponent<CreditsPanel>();
        if (creditsPanelController == null)
            creditsPanelController = Undo.AddComponent<CreditsPanel>(creditsPanel);
        Undo.RecordObject(creditsPanelController, "Ligar dados do painel de creditos");
        creditsPanelController.creditsData = creditsData;
        creditsPanelController.menuController = controller;
        creditsPanelController.creditsText = creditsText;
        creditsPanelController.scrollRect = creditsScrollRect;
        EditorUtility.SetDirty(creditsPanelController);

        Undo.RecordObject(mainPanel, "Mostrar menu principal");
        Undo.RecordObject(controlsPanel, "Ocultar painel de controles");
        Undo.RecordObject(creditsPanel, "Ocultar painel de creditos");
        mainPanel.SetActive(true);
        controlsPanel.SetActive(false);
        creditsPanel.SetActive(false);

        Undo.RecordObject(controller, "Ligar botoes da Tela Inicial");
        controller.mainPanel = mainPanel;
        controller.controlsPanel = controlsPanel;
        controller.creditsPanel = creditsPanel;
        controller.startButton = startButton;
        controller.controlsButton = controlsButton;
        controller.creditsButton = creditsButton;
        controller.quitButton = quitButton;
        controller.backButton = backButton;
        controller.closeCreditsButton = closeCreditsButton;
        controller.gameplaySceneName = "SampleScene";
        EditorUtility.SetDirty(controller);

        GarantirEventSystem(scene);
        EditorSceneManager.MarkSceneDirty(scene);
        return true;
    }

    private static ScrollRect GarantirCreditsScrollView(
        Transform creditsPanel,
        TMP_FontAsset font,
        out TextMeshProUGUI creditsText)
    {
        Transform scrollViewTransform = creditsPanel.Find("CreditsScrollView");
        GameObject scrollViewObject = scrollViewTransform != null
            ? scrollViewTransform.gameObject
            : EditorUIFactory.CriarObjetoUI(
                "CreditsScrollView", creditsPanel, typeof(Image), typeof(ScrollRect));

        Image scrollBackground = scrollViewObject.GetComponent<Image>();
        if (scrollBackground == null)
            scrollBackground = Undo.AddComponent<Image>(scrollViewObject);
        Undo.RecordObject(scrollBackground, "Configurar fundo da rolagem de creditos");
        scrollBackground.color = RowColor;
        scrollBackground.raycastTarget = true;

        RectTransform scrollViewRect = scrollViewObject.GetComponent<RectTransform>();
        Undo.RecordObject(scrollViewRect, "Posicionar rolagem de creditos");
        scrollViewRect.localScale = Vector3.one;
        EditorUIFactory.DefinirRectCentral(
            scrollViewRect,
            new Vector2(0f, -5f),
            new Vector2(640f, 280f));

        ScrollRect scrollRect = scrollViewObject.GetComponent<ScrollRect>();
        if (scrollRect == null)
            scrollRect = Undo.AddComponent<ScrollRect>(scrollViewObject);

        Transform viewportTransform = scrollViewObject.transform.Find("Viewport");
        GameObject viewportObject = viewportTransform != null
            ? viewportTransform.gameObject
            : EditorUIFactory.CriarObjetoUI(
                "Viewport", scrollViewObject.transform, typeof(Image), typeof(RectMask2D));

        Image viewportImage = viewportObject.GetComponent<Image>();
        if (viewportImage == null)
            viewportImage = Undo.AddComponent<Image>(viewportObject);
        Undo.RecordObject(viewportImage, "Configurar area visivel dos creditos");
        viewportImage.color = new Color(1f, 1f, 1f, 0f);
        viewportImage.raycastTarget = true;

        RectMask2D mask = viewportObject.GetComponent<RectMask2D>();
        if (mask == null)
            mask = Undo.AddComponent<RectMask2D>(viewportObject);

        RectTransform viewportRect = viewportObject.GetComponent<RectTransform>();
        Undo.RecordObject(viewportRect, "Ajustar area visivel dos creditos");
        viewportRect.localScale = Vector3.one;
        viewportRect.anchorMin = Vector2.zero;
        viewportRect.anchorMax = Vector2.one;
        viewportRect.offsetMin = Vector2.zero;
        viewportRect.offsetMax = Vector2.zero;

        Transform contentTransform = viewportObject.transform.Find("CreditsScrollContent");
        GameObject contentObject = contentTransform != null
            ? contentTransform.gameObject
            : EditorUIFactory.CriarObjetoUI(
                "CreditsScrollContent",
                viewportObject.transform,
                typeof(CanvasRenderer),
                typeof(TextMeshProUGUI),
                typeof(ContentSizeFitter));

        creditsText = contentObject.GetComponent<TextMeshProUGUI>();
        if (creditsText == null)
        {
            if (contentObject.GetComponent<CanvasRenderer>() == null)
                Undo.AddComponent<CanvasRenderer>(contentObject);
            creditsText = Undo.AddComponent<TextMeshProUGUI>(contentObject);
        }

        ContentSizeFitter sizeFitter = contentObject.GetComponent<ContentSizeFitter>();
        if (sizeFitter == null)
            sizeFitter = Undo.AddComponent<ContentSizeFitter>(contentObject);
        Undo.RecordObject(sizeFitter, "Ajustar altura do texto de creditos");
        sizeFitter.horizontalFit = ContentSizeFitter.FitMode.Unconstrained;
        sizeFitter.verticalFit = ContentSizeFitter.FitMode.PreferredSize;

        RectTransform contentRect = contentObject.GetComponent<RectTransform>();
        Undo.RecordObject(contentRect, "Ajustar conteudo rolavel de creditos");
        contentRect.localScale = Vector3.one;
        contentRect.anchorMin = new Vector2(0f, 1f);
        contentRect.anchorMax = new Vector2(1f, 1f);
        contentRect.pivot = new Vector2(0.5f, 1f);
        contentRect.anchoredPosition = Vector2.zero;
        contentRect.sizeDelta = Vector2.zero;

        Undo.RecordObject(creditsText, "Configurar tipografia dos creditos");
        creditsText.font = font;
        creditsText.fontSize = 22f;
        creditsText.color = Color.white;
        creditsText.alignment = TextAlignmentOptions.TopLeft;
        creditsText.fontStyle = FontStyles.Normal;
        creditsText.textWrappingMode = TextWrappingModes.Normal;
        creditsText.margin = new Vector4(20f, 16f, 20f, 16f);
        creditsText.raycastTarget = false;

        Undo.RecordObject(scrollRect, "Configurar rolagem de creditos");
        scrollRect.viewport = viewportRect;
        scrollRect.content = contentRect;
        scrollRect.horizontal = false;
        scrollRect.vertical = true;
        scrollRect.movementType = ScrollRect.MovementType.Clamped;
        scrollRect.inertia = false;
        scrollRect.scrollSensitivity = 24f;

        EditorUtility.SetDirty(scrollBackground);
        EditorUtility.SetDirty(viewportImage);
        EditorUtility.SetDirty(mask);
        EditorUtility.SetDirty(sizeFitter);
        EditorUtility.SetDirty(creditsText);
        EditorUtility.SetDirty(scrollRect);
        return scrollRect;
    }

    private static GameObject EncontrarPainel(
        GameObject canvasObject,
        GameObject referencia,
        string name,
        Vector2 size)
    {
        if (referencia != null)
            return referencia;

        Transform existing = canvasObject.transform.Find(name);
        return existing != null
            ? existing.gameObject
            : CriarPainel(canvasObject.transform, name, size);
    }

    private static void AjustarPainel(GameObject panel, Vector2 size)
    {
        RectTransform rect = panel.GetComponent<RectTransform>();
        if (rect == null)
            return;

        Undo.RecordObject(rect, "Ajustar painel da Tela Inicial");
        rect.localScale = Vector3.one;
        EditorUIFactory.DefinirRectCentral(rect, Vector2.zero, size);
        EditorUtility.SetDirty(rect);
    }

    private static void GarantirTexto(
        Transform parent,
        string objectName,
        TMP_FontAsset font,
        string content,
        float fontSize,
        Color color,
        TextAlignmentOptions alignment,
        FontStyles style,
        Vector2 position,
        Vector2 size)
    {
        Transform child = parent.Find(objectName);
        TextMeshProUGUI text = child != null ? child.GetComponent<TextMeshProUGUI>() : null;
        if (text == null)
        {
            text = EditorUIFactory.CriarTexto(objectName, parent, font, content, fontSize,
                color, alignment, style, position, size);
            return;
        }

        Undo.RecordObject(text, "Atualizar texto da Tela Inicial");
        Undo.RecordObject(text.rectTransform, "Ajustar texto da Tela Inicial");
        text.font = font;
        text.text = content;
        text.fontSize = fontSize;
        text.color = color;
        text.alignment = alignment;
        text.fontStyle = style;
        text.textWrappingMode = TextWrappingModes.NoWrap;
        text.raycastTarget = false;
        EditorUIFactory.DefinirRectCentral(text.rectTransform, position, size);
        EditorUtility.SetDirty(text);
    }

    private static void GarantirImagem(
        Transform parent,
        string objectName,
        Color color,
        Vector2 position,
        Vector2 size)
    {
        Transform child = parent.Find(objectName);
        Image image = child != null ? child.GetComponent<Image>() : null;
        if (image == null)
        {
            EditorUIFactory.CriarImagem(objectName, parent, color, false, position, size);
            return;
        }

        Undo.RecordObject(image, "Atualizar detalhe da Tela Inicial");
        Undo.RecordObject(image.rectTransform, "Ajustar detalhe da Tela Inicial");
        image.color = color;
        image.raycastTarget = false;
        EditorUIFactory.DefinirRectCentral(image.rectTransform, position, size);
        EditorUtility.SetDirty(image);
    }

    private static Button GarantirBotao(
        Transform parent,
        string objectName,
        string label,
        TMP_FontAsset font,
        Color color,
        Vector2 position,
        Vector2 size)
    {
        Transform child = parent.Find(objectName);
        Button button = child != null ? child.GetComponent<Button>() : null;
        if (button == null && child == null)
        {
            button = EditorUIFactory.CriarBotao(parent, objectName, label, font,
                color, AccentColor, position, size);
        }
        else
        {
            if (button == null)
                button = Undo.AddComponent<Button>(child.gameObject);

            Undo.RecordObject(button, "Atualizar botao da Tela Inicial");
            Undo.RecordObject(button.transform, "Ajustar botao da Tela Inicial");
            RectTransform rect = button.GetComponent<RectTransform>();
            rect.localScale = Vector3.one;
            EditorUIFactory.DefinirRectCentral(rect, position, size);

            Image image = button.GetComponent<Image>();
            if (image == null)
                image = Undo.AddComponent<Image>(button.gameObject);

            Undo.RecordObject(image, "Atualizar cor do botao da Tela Inicial");
            image.color = color;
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
        }

        TMP_Text labelText = button.GetComponentInChildren<TMP_Text>(true);
        if (labelText == null)
        {
            labelText = EditorUIFactory.CriarTexto(label, button.transform, font, label,
                24f, Color.white, TextAlignmentOptions.Center, FontStyles.Bold,
                Vector2.zero, Vector2.zero);
            labelText.rectTransform.anchorMin = Vector2.zero;
            labelText.rectTransform.anchorMax = Vector2.one;
            labelText.rectTransform.offsetMin = new Vector2(12f, 0f);
            labelText.rectTransform.offsetMax = new Vector2(-12f, 0f);
        }
        else
        {
            Undo.RecordObject(labelText, "Atualizar rotulo do botao");
            labelText.text = label;
            labelText.font = font;
            labelText.textWrappingMode = TextWrappingModes.NoWrap;
            EditorUtility.SetDirty(labelText);
        }

        EditorUtility.SetDirty(button);
        return button;
    }

    private static void CriarConteudoControles(Transform parent, TMP_FontAsset font)
    {
        GarantirTexto(parent, "ControlsTitle", font, "CONTROLES", 42f,
            AccentColor, TextAlignmentOptions.Center, FontStyles.Bold,
            new Vector2(0f, 345f), new Vector2(900f, 58f));
        GarantirTexto(parent, "ControlsSubtitle", font, "AÇÕES DO BIP", 17f,
            Color.white, TextAlignmentOptions.Center, FontStyles.Normal,
            new Vector2(0f, 295f), new Vector2(900f, 32f));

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
            CriarLinhaDeControle(parent, font, rows[i, 0], rows[i, 1], 205f - i * 66f);

        GarantirBotao(parent, "BackButton", "Voltar", font,
            SecondaryButtonColor, new Vector2(0f, -350f), StandardButtonSize);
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
            Undo.RegisterCreatedObjectUndo(eventSystemObject, "Criar EventSystem da Tela Inicial");
            eventSystem = Undo.AddComponent<EventSystem>(eventSystemObject);
        }

        Undo.RecordObject(eventSystem, "Configurar EventSystem da Tela Inicial");
        eventSystem.sendNavigationEvents = true;

        if (eventSystem.GetComponent<InputSystemUIInputModule>() == null)
        {
            StandaloneInputModule legacyModule = eventSystem.GetComponent<StandaloneInputModule>();
            if (legacyModule != null)
                Undo.DestroyObjectImmediate(legacyModule);

            Undo.AddComponent<InputSystemUIInputModule>(eventSystem.gameObject);
        }

        EditorUtility.SetDirty(eventSystem);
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
        GameObject panel = EditorUIFactory.CriarObjetoUI(name, parent, typeof(Image));
        RectTransform rect = panel.GetComponent<RectTransform>();
        EditorUIFactory.DefinirRectCentral(rect, Vector2.zero, size);

        Image image = panel.GetComponent<Image>();
        image.color = PanelColor;
        image.raycastTarget = false;

        Outline outline = Undo.AddComponent<Outline>(panel);
        outline.effectColor = new Color32(33, 70, 91, 210);
        outline.effectDistance = new Vector2(1f, -1f);
        return panel;
    }

    private static void CriarLinhaDeControle(
        Transform parent,
        TMP_FontAsset font,
        string action,
        string binding,
        float y)
    {
        GameObject row = EditorUIFactory.CriarObjetoUI("ControlRow_" + action, parent, typeof(Image));
        RectTransform rowRect = row.GetComponent<RectTransform>();
        EditorUIFactory.DefinirRectCentral(rowRect, new Vector2(0f, y), new Vector2(880f, 56f));

        Image image = row.GetComponent<Image>();
        image.color = RowColor;
        image.raycastTarget = false;

        TextMeshProUGUI actionText = EditorUIFactory.CriarTexto("Action", row.transform, font, action, 18f, AccentColor,
            TextAlignmentOptions.MidlineLeft, FontStyles.Bold, Vector2.zero, Vector2.zero);
        actionText.rectTransform.anchorMin = new Vector2(0f, 0f);
        actionText.rectTransform.anchorMax = new Vector2(0.43f, 1f);
        actionText.rectTransform.offsetMin = new Vector2(20f, 0f);
        actionText.rectTransform.offsetMax = Vector2.zero;

        TextMeshProUGUI bindingText = EditorUIFactory.CriarTexto("Binding", row.transform, font, binding, 17f, Color.white,
            TextAlignmentOptions.MidlineRight, FontStyles.Normal, Vector2.zero, Vector2.zero);
        bindingText.rectTransform.anchorMin = new Vector2(0.43f, 0f);
        bindingText.rectTransform.anchorMax = new Vector2(1f, 1f);
        bindingText.rectTransform.offsetMin = new Vector2(8f, 0f);
        bindingText.rectTransform.offsetMax = new Vector2(-20f, 0f);
        bindingText.textWrappingMode = TextWrappingModes.NoWrap;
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

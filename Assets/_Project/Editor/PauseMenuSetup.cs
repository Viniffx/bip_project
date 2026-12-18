using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public static class PauseMenuSetup
{
    private const string GameplayScenePath = "Assets/Scenes/SampleScene.unity";
    private const string CanvasName = "GameEndCanvas";

    private static readonly Color OverlayColor = new Color32(7, 17, 29, 218);
    private static readonly Color PanelColor = new Color32(13, 31, 49, 250);
    private static readonly Color AccentColor = new Color32(55, 211, 232, 255);
    private static readonly Color PrimaryButtonColor = new Color32(16, 113, 132, 255);
    private static readonly Color SecondaryButtonColor = new Color32(21, 48, 69, 255);
    private static readonly Vector2 ButtonSize = new Vector2(410f, 68f);

    internal static void CriarNoCanvasDaCenaAberta()
    {
        if (EditorApplication.isPlayingOrWillChangePlaymode)
        {
            EditorUtility.DisplayDialog(
                "Menu de Pausa",
                "Saia do Play Mode antes de criar o menu de pausa.",
                "OK");
            return;
        }

        Scene scene = SceneManager.GetActiveScene();
        if (scene.path != GameplayScenePath)
        {
            if (AssetDatabase.LoadAssetAtPath<SceneAsset>(GameplayScenePath) == null)
            {
                EditorUtility.DisplayDialog(
                    "Menu de Pausa",
                    $"A cena de jogo não foi encontrada: {GameplayScenePath}",
                    "OK");
                return;
            }

            if (!CenasAbertasEstaoSalvas())
                return;

            scene = EditorSceneManager.OpenScene(GameplayScenePath, OpenSceneMode.Single);
        }

        if (!scene.IsValid() || !scene.isLoaded)
        {
            EditorUtility.DisplayDialog("Menu de Pausa", "Não há uma cena aberta.", "OK");
            return;
        }

        if (scene.isDirty)
        {
            EditorUtility.DisplayDialog(
                "Menu de Pausa",
                $"Salve a cena '{scene.name}' e execute o comando novamente.",
                "OK");
            return;
        }

        GameObject player = EncontrarJogador(scene);
        PlayerMovement playerMovement = player != null ? player.GetComponent<PlayerMovement>() : null;
        PlayerCombat playerCombat = player != null
            ? player.GetComponentInChildren<PlayerCombat>(true)
            : null;
        PlayerCameraController playerCamera = EncontrarComponente<PlayerCameraController>(scene);

        if (player == null || playerMovement == null || playerCombat == null || playerCamera == null)
        {
            EditorUtility.DisplayDialog(
                "Menu de Pausa",
                "Abra Assets/Scenes/SampleScene.unity e confirme que o Bip tem PlayerMovement, PlayerCombat e PlayerCameraController.",
                "OK");
            return;
        }

        TMP_FontAsset font = TMP_Settings.GetFontAsset();
        if (font == null)
        {
            font = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(
                "Assets/TextMesh Pro/Resources/Fonts & Materials/LiberationSans SDF.asset");
        }

        if (font == null)
        {
            EditorUtility.DisplayDialog(
                "Menu de Pausa",
                "Não foi encontrada uma fonte TMP para os botões.",
                "OK");
            return;
        }

        GameEndScreenController gameEndController = EncontrarComponente<GameEndScreenController>(scene);
        GameObject canvasObject = EncontrarCanvas(scene, gameEndController);
        if (canvasObject == null)
            canvasObject = CriarCanvas();

        ConfigurarCanvas(canvasObject);

        PauseMenu pauseMenu = canvasObject.GetComponent<PauseMenu>();
        if (pauseMenu == null)
            pauseMenu = Undo.AddComponent<PauseMenu>(canvasObject);

        GameObject pausePanel = GarantirPausePanel(canvasObject.transform);
        GarantirPainelPrincipal(pausePanel.transform);
        GarantirTexto(pausePanel.transform.Find("PauseCard"), "PauseTitle", font,
            "Pausa", 54f, AccentColor, TextAlignmentOptions.Center,
            FontStyles.Bold, new Vector2(0f, 166f), new Vector2(660f, 74f));
        GarantirImagem(pausePanel.transform.Find("PauseCard"), "PauseAccent", AccentColor,
            new Vector2(0f, 112f), new Vector2(96f, 4f));

        Transform card = pausePanel.transform.Find("PauseCard");
        Button continueButton = GarantirBotao(card, "ContinueButton", "Continuar", font,
            PrimaryButtonColor, new Vector2(0f, 38f));
        Button mainMenuButton = GarantirBotao(card, "MainMenuButton", "Menu principal", font,
            SecondaryButtonColor, new Vector2(0f, -52f));
        Button quitButton = GarantirBotao(card, "QuitButton", "Sair", font,
            SecondaryButtonColor, new Vector2(0f, -142f));

        Undo.RecordObject(pauseMenu, "Ligar menu de pausa");
        pauseMenu.pausePanel = pausePanel;
        pauseMenu.continueButton = continueButton;
        pauseMenu.mainMenuButton = mainMenuButton;
        pauseMenu.quitButton = quitButton;
        pauseMenu.playerMovement = playerMovement;
        pauseMenu.playerCombat = playerCombat;
        pauseMenu.playerCameraController = playerCamera;
        pauseMenu.dialogueUI = EncontrarComponente<DialogueUI>(scene);
        pauseMenu.gameEndScreenController = gameEndController;
        EditorUtility.SetDirty(pauseMenu);

        if (gameEndController != null)
        {
            if (!GameEndScreensSetup.AtualizarInterface(
                    gameEndController.gameObject,
                    gameEndController))
            {
                return;
            }
        }

        GarantirEventSystem(scene);
        Undo.RecordObject(canvasObject.transform, "Exibir menu de pausa acima da interface");
        pausePanel.transform.SetAsLastSibling();
        Undo.RecordObject(pausePanel, "Deixar menu de pausa fechado");
        pausePanel.SetActive(false);

        EditorSceneManager.MarkSceneDirty(scene);
        if (!EditorSceneManager.SaveScene(scene))
        {
            EditorUtility.DisplayDialog("Menu de Pausa", "Não foi possível salvar a cena aberta.", "OK");
            return;
        }

        Selection.activeGameObject = canvasObject;
        Debug.Log($"Menu de pausa configurado na cena {scene.name}.");
    }

    private static GameObject GarantirPausePanel(Transform canvas)
    {
        Transform existing = canvas.Find("PausePanel");
        GameObject panel = existing != null
            ? existing.gameObject
            : EditorUIFactory.CriarObjetoUI("PausePanel", canvas, typeof(Image));

        RectTransform rect = panel.GetComponent<RectTransform>();
        Undo.RecordObject(rect, "Ajustar fundo do menu de pausa");
        rect.localScale = Vector3.one;
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.offsetMin = Vector2.zero;
        rect.offsetMax = Vector2.zero;

        Image image = panel.GetComponent<Image>();
        if (image == null)
            image = Undo.AddComponent<Image>(panel);
        Undo.RecordObject(image, "Configurar fundo do menu de pausa");
        image.color = OverlayColor;
        image.raycastTarget = true;
        return panel;
    }

    private static void GarantirPainelPrincipal(Transform pausePanel)
    {
        Transform existing = pausePanel.Find("PauseCard");
        GameObject card = existing != null
            ? existing.gameObject
            : EditorUIFactory.CriarObjetoUI("PauseCard", pausePanel, typeof(Image));

        RectTransform rect = card.GetComponent<RectTransform>();
        Undo.RecordObject(rect, "Ajustar painel central de pausa");
        rect.localScale = Vector3.one;
        EditorUIFactory.DefinirRectCentral(rect, Vector2.zero, new Vector2(760f, 480f));

        Image image = card.GetComponent<Image>();
        if (image == null)
            image = Undo.AddComponent<Image>(card);
        Undo.RecordObject(image, "Configurar painel central de pausa");
        image.color = PanelColor;
        image.raycastTarget = false;

        Outline outline = card.GetComponent<Outline>();
        if (outline == null)
            outline = Undo.AddComponent<Outline>(card);
        Undo.RecordObject(outline, "Adicionar contorno ao painel de pausa");
        outline.effectColor = new Color32(33, 70, 91, 210);
        outline.effectDistance = new Vector2(1f, -1f);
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
        Transform existing = parent.Find(objectName);
        TextMeshProUGUI text = existing != null ? existing.GetComponent<TextMeshProUGUI>() : null;
        if (text == null)
        {
            text = EditorUIFactory.CriarTexto(objectName, parent, font, content, fontSize,
                color, alignment, style, position, size);
            return;
        }

        Undo.RecordObject(text, "Atualizar texto do menu de pausa");
        Undo.RecordObject(text.rectTransform, "Ajustar texto do menu de pausa");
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
        Transform existing = parent.Find(objectName);
        Image image = existing != null ? existing.GetComponent<Image>() : null;
        if (image == null)
        {
            EditorUIFactory.CriarImagem(objectName, parent, color, false, position, size);
            return;
        }

        Undo.RecordObject(image, "Atualizar detalhe do menu de pausa");
        Undo.RecordObject(image.rectTransform, "Ajustar detalhe do menu de pausa");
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
        Vector2 position)
    {
        Transform existing = parent.Find(objectName);
        Button button = existing != null ? existing.GetComponent<Button>() : null;
        if (button == null && existing == null)
        {
            button = EditorUIFactory.CriarBotao(parent, objectName, label, font,
                color, AccentColor, position, ButtonSize, 22f);
        }
        else
        {
            if (button == null)
                button = Undo.AddComponent<Button>(existing.gameObject);

            Undo.RecordObject(button, "Configurar botao do menu de pausa");
            Undo.RecordObject(button.transform, "Ajustar botao do menu de pausa");
            RectTransform rect = button.GetComponent<RectTransform>();
            rect.localScale = Vector3.one;
            EditorUIFactory.DefinirRectCentral(rect, position, ButtonSize);

            Image image = button.GetComponent<Image>();
            if (image == null)
                image = Undo.AddComponent<Image>(button.gameObject);
            Undo.RecordObject(image, "Configurar cor do botao de pausa");
            image.color = color;
            button.targetGraphic = image;
            button.navigation = new Navigation { mode = Navigation.Mode.Automatic };

            TMP_Text buttonText = button.GetComponentInChildren<TMP_Text>(true);
            if (buttonText != null)
            {
                Undo.RecordObject(buttonText, "Atualizar rotulo do botao de pausa");
                buttonText.text = label;
                buttonText.font = font;
                buttonText.textWrappingMode = TextWrappingModes.NoWrap;
                EditorUtility.SetDirty(buttonText);
            }
        }

        EditorUtility.SetDirty(button);
        return button;
    }

    private static GameObject EncontrarCanvas(Scene scene, GameEndScreenController gameEndController)
    {
        if (gameEndController != null && gameEndController.GetComponent<Canvas>() != null)
            return gameEndController.gameObject;

        foreach (GameObject root in scene.GetRootGameObjects())
        {
            if (root.name == CanvasName && root.GetComponent<Canvas>() != null)
                return root;
        }

        foreach (GameObject root in scene.GetRootGameObjects())
        {
            Canvas canvas = root.GetComponent<Canvas>();
            if (canvas != null && canvas.renderMode == RenderMode.ScreenSpaceOverlay)
                return root;
        }

        return null;
    }

    private static GameObject CriarCanvas()
    {
        GameObject canvasObject = EditorUIFactory.CriarObjetoRaiz(
            "PauseCanvas",
            typeof(RectTransform),
            typeof(Canvas),
            typeof(CanvasScaler),
            typeof(GraphicRaycaster));

        Canvas canvas = canvasObject.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 250;

        CanvasScaler scaler = canvasObject.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920f, 1080f);
        scaler.matchWidthOrHeight = 0.5f;
        return canvasObject;
    }

    private static void ConfigurarCanvas(GameObject canvasObject)
    {
        Canvas canvas = canvasObject.GetComponent<Canvas>();
        if (canvas == null)
            canvas = Undo.AddComponent<Canvas>(canvasObject);
        Undo.RecordObject(canvas, "Configurar Canvas do menu de pausa");
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;

        CanvasScaler scaler = canvasObject.GetComponent<CanvasScaler>();
        if (scaler == null)
            scaler = Undo.AddComponent<CanvasScaler>(canvasObject);
        Undo.RecordObject(scaler, "Configurar escala do menu de pausa");
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920f, 1080f);
        scaler.matchWidthOrHeight = 0.5f;

        if (canvasObject.GetComponent<GraphicRaycaster>() == null)
            Undo.AddComponent<GraphicRaycaster>(canvasObject);
    }

    private static void GarantirEventSystem(Scene scene)
    {
        EventSystem eventSystem = EncontrarComponente<EventSystem>(scene);
        if (eventSystem == null)
        {
            GameObject eventSystemObject = new GameObject("EventSystem");
            Undo.RegisterCreatedObjectUndo(eventSystemObject, "Criar EventSystem do menu de pausa");
            eventSystem = Undo.AddComponent<EventSystem>(eventSystemObject);
        }

        if (eventSystem.GetComponent<InputSystemUIInputModule>() == null &&
            eventSystem.GetComponents<BaseInputModule>().Length == 0)
        {
            Undo.AddComponent<InputSystemUIInputModule>(eventSystem.gameObject);
        }
    }

    private static GameObject EncontrarJogador(Scene scene)
    {
        foreach (GameObject root in scene.GetRootGameObjects())
        {
            foreach (Transform candidate in root.GetComponentsInChildren<Transform>(true))
            {
                if (candidate.CompareTag("Player"))
                    return candidate.gameObject;
            }
        }

        return null;
    }

    private static T EncontrarComponente<T>(Scene scene) where T : Component
    {
        foreach (GameObject root in scene.GetRootGameObjects())
        {
            T component = root.GetComponentInChildren<T>(true);
            if (component != null)
                return component;
        }

        return null;
    }

    private static bool CenasAbertasEstaoSalvas()
    {
        for (int index = 0; index < SceneManager.sceneCount; index++)
        {
            Scene openScene = SceneManager.GetSceneAt(index);
            if (!openScene.isDirty)
                continue;

            EditorUtility.DisplayDialog(
                "Menu de Pausa",
                $"Salve a cena '{openScene.name}' e execute o comando novamente.",
                "OK");
            return false;
        }

        return true;
    }
}

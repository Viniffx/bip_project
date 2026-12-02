using UnityEditor;
using UnityEditor.Animations;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using System.Collections.Generic;
using TMPro;

public static class Aula2Setup
{
    [MenuItem("bip_project/Aula 3/Restaurar Câmera Principal")]
    private static void RestaurarCameraPrincipal()
    {
        if (EditorApplication.isPlayingOrWillChangePlaymode)
        {
            EditorUtility.DisplayDialog(
                "Câmera Principal",
                "Saia do Play Mode antes de restaurar a câmera.",
                "OK");
            return;
        }

        GameObject player = GameObject.FindWithTag("Player");
        if (player == null)
        {
            EditorUtility.DisplayDialog(
                "Câmera Principal",
                "Nenhum Bip ativo com a tag Player foi encontrado na cena.",
                "OK");
            return;
        }

        Camera camera = Camera.main;
        GameObject cameraObject = camera != null
            ? camera.gameObject
            : GameObject.Find("Main Camera");
        bool createdCameraObject = cameraObject == null;
        if (createdCameraObject)
        {
            cameraObject = new GameObject("Main Camera");
            Undo.RegisterCreatedObjectUndo(cameraObject, "Restaurar Câmera Principal");
        }

        Undo.RecordObject(cameraObject, "Definir Câmera Principal");
        cameraObject.name = "Main Camera";
        cameraObject.tag = "MainCamera";
        camera = cameraObject.GetComponent<Camera>();
        if (camera == null)
            camera = Undo.AddComponent<Camera>(cameraObject);

        Undo.RecordObject(camera, "Configurar Câmera Principal");
        camera.enabled = true;
        camera.clearFlags = CameraClearFlags.Skybox;
        camera.fieldOfView = 60f;
        camera.nearClipPlane = 0.1f;
        camera.farClipPlane = 1000f;

        if (cameraObject.GetComponent<AudioListener>() == null &&
            Object.FindAnyObjectByType<AudioListener>() == null)
        {
            Undo.AddComponent<AudioListener>(cameraObject);
        }

        if (createdCameraObject)
        {
            cameraObject.transform.position = player.transform.position + new Vector3(0f, 2f, -6f);
            cameraObject.transform.rotation = Quaternion.Euler(
                20f,
                player.transform.eulerAngles.y,
                0f);
        }

        PlayerCameraController cameraController =
            cameraObject.GetComponent<PlayerCameraController>();
        if (cameraController == null)
            cameraController = Undo.AddComponent<PlayerCameraController>(cameraObject);

        Undo.RecordObject(cameraController, "Ligar Câmera ao Bip");
        cameraController.target = player.transform;
        EditorUtility.SetDirty(cameraController);

        PlayerMovement movement = player.GetComponent<PlayerMovement>();
        if (movement != null)
        {
            Undo.RecordObject(movement, "Ligar câmera ao movimento do Bip");
            movement.cam = camera;
            EditorUtility.SetDirty(movement);
        }

        Selection.activeGameObject = cameraObject;
        EditorSceneManager.MarkSceneDirty(SceneManager.GetActiveScene());
        EditorUtility.DisplayDialog(
            "Câmera Principal",
            "Câmera restaurada e ligada ao Bip. Salve a cena.",
            "OK");
    }

    [MenuItem("bip_project/Aula 3/Restaurar Câmera Principal", true)]
    private static bool PodeRestaurarCameraPrincipal()
    {
        return !EditorApplication.isPlayingOrWillChangePlaymode;
    }

    [MenuItem("bip_project/Aula 2/Criar Barra de Vida")]
    private static void CriarBarraDeVida()
    {
        if (EditorApplication.isPlayingOrWillChangePlaymode)
        {
            EditorUtility.DisplayDialog(
                "Barra de Vida",
                "Saia do Play Mode antes de criar a barra de vida.",
                "OK");
            return;
        }

        GameObject player = GameObject.FindWithTag("Player");
        if (player == null)
        {
            EditorUtility.DisplayDialog(
                "Barra de Vida",
                "Nenhum objeto ativo com a tag Player foi encontrado na cena.",
                "OK");
            return;
        }

        Health health = player.GetComponent<Health>();
        if (health == null)
            health = Undo.AddComponent<Health>(player);

        GameObject canvasObject = new GameObject(
            "Health Canvas",
            typeof(RectTransform),
            typeof(Canvas),
            typeof(CanvasScaler),
            typeof(GraphicRaycaster));
        Undo.RegisterCreatedObjectUndo(canvasObject, "Criar Canvas da Barra de Vida");

        Canvas canvas = canvasObject.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;

        CanvasScaler scaler = canvasObject.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920f, 1080f);
        scaler.matchWidthOrHeight = 0.5f;

        GameObject sliderObject = new GameObject(
            "Health Slider",
            typeof(RectTransform),
            typeof(Image),
            typeof(Slider));
        Undo.RegisterCreatedObjectUndo(sliderObject, "Criar Slider de Vida");
        sliderObject.transform.SetParent(canvasObject.transform, false);

        RectTransform sliderRect = sliderObject.GetComponent<RectTransform>();
        sliderRect.anchorMin = new Vector2(0f, 1f);
        sliderRect.anchorMax = new Vector2(0f, 1f);
        sliderRect.pivot = new Vector2(0f, 1f);
        sliderRect.anchoredPosition = new Vector2(40f, -40f);
        sliderRect.sizeDelta = new Vector2(300f, 16f);

        Image background = sliderObject.GetComponent<Image>();
        background.color = new Color(0.08f, 0.08f, 0.08f, 0.85f);

        RectTransform fillArea = CriarRectTransform("Fill Area", sliderRect);
        fillArea.anchorMin = Vector2.zero;
        fillArea.anchorMax = Vector2.one;
        fillArea.offsetMin = new Vector2(4f, 4f);
        fillArea.offsetMax = new Vector2(-4f, -4f);

        GameObject fillObject = new GameObject(
            "Fill",
            typeof(RectTransform),
            typeof(Image));
        Undo.RegisterCreatedObjectUndo(fillObject, "Criar Preenchimento da Barra");
        fillObject.transform.SetParent(fillArea, false);

        RectTransform fillRect = fillObject.GetComponent<RectTransform>();
        fillRect.anchorMin = Vector2.zero;
        fillRect.anchorMax = new Vector2(1f, 1f);
        fillRect.pivot = new Vector2(0f, 0.5f);

        Image fillImage = fillObject.GetComponent<Image>();
        fillImage.color = Color.cyan;
        fillImage.raycastTarget = false;

        Slider slider = sliderObject.GetComponent<Slider>();
        slider.minValue = 0f;
        slider.maxValue = 1f;
        slider.value = 1f;
        slider.direction = Slider.Direction.LeftToRight;
        slider.fillRect = fillRect;
        slider.handleRect = null;
        slider.targetGraphic = fillImage;
        slider.navigation = new Navigation { mode = Navigation.Mode.None };

        HealthBar healthBar = Undo.AddComponent<HealthBar>(sliderObject);
        Undo.RecordObject(healthBar, "Ligar Barra de Vida ao Bip");
        healthBar.health = health;
        healthBar.slider = slider;

        Selection.activeGameObject = canvasObject;
        EditorSceneManager.MarkSceneDirty(SceneManager.GetActiveScene());
    }

    [MenuItem("bip_project/Aula 2/Criar Barra de Vida", true)]
    private static bool PodeCriarBarraDeVida()
    {
        return !EditorApplication.isPlayingOrWillChangePlaymode;
    }

    [MenuItem("bip_project/Aula 2/Criar Falas do Lumen")]
    private static void CriarFalasDoLumen()
    {
        if (EditorApplication.isPlayingOrWillChangePlaymode)
        {
            EditorUtility.DisplayDialog(
                "Falas do Lumen",
                "Saia do Play Mode antes de criar o asset de diálogo.",
                "OK");
            return;
        }

        const string assetPath = "Assets/_Project/Data/Lumen_Intro.asset";
        DialogueData dialogue = AssetDatabase.LoadAssetAtPath<DialogueData>(assetPath);
        if (dialogue == null)
        {
            UnityEngine.Object existingAsset = AssetDatabase.LoadMainAssetAtPath(assetPath);
            if (existingAsset != null)
            {
                EditorUtility.DisplayDialog(
                    "Falas do Lumen",
                    "Já existe um asset nesse caminho, mas ele não é um DialogueData.",
                    "OK");
                return;
            }

            dialogue = ScriptableObject.CreateInstance<DialogueData>();
            AssetDatabase.CreateAsset(dialogue, assetPath);
        }

        if (dialogue.lines == null || dialogue.lines.Count == 0)
        {
            dialogue.speakerName = "Arcano Lumen";
            dialogue.unlocksLightPulse = true;
            dialogue.lines = new List<string>
            {
                "Bip! Você ainda brilha azul.",
                "O Imperador Rubro roubou o Núcleo Aurora.",
                "Leve o Pulso de Luz. Use quando ele baixar a guarda."
            };

            EditorUtility.SetDirty(dialogue);
            AssetDatabase.SaveAssets();
        }

        EditorUtility.FocusProjectWindow();
        Selection.activeObject = dialogue;
    }

    [MenuItem("bip_project/Aula 2/Criar Falas do Lumen", true)]
    private static bool PodeCriarFalasDoLumen()
    {
        return !EditorApplication.isPlayingOrWillChangePlaymode;
    }

    [MenuItem("bip_project/Aula 2/Criar Caixa de Diálogo")]
    private static void CriarCaixaDeDialogo()
    {
        if (EditorApplication.isPlayingOrWillChangePlaymode)
        {
            EditorUtility.DisplayDialog(
                "Caixa de Diálogo",
                "Saia do Play Mode antes de criar a caixa de diálogo.",
                "OK");
            return;
        }

        GameObject player = GameObject.FindWithTag("Player");
        if (player == null)
        {
            EditorUtility.DisplayDialog(
                "Caixa de Diálogo",
                "Nenhum objeto ativo com a tag Player foi encontrado na cena.",
                "OK");
            return;
        }

        PlayerMovement playerMovement = player.GetComponent<PlayerMovement>();
        if (playerMovement == null)
        {
            EditorUtility.DisplayDialog(
                "Caixa de Diálogo",
                "O objeto com a tag Player precisa ter PlayerMovement.",
                "OK");
            return;
        }

        GameObject speaker = GameObject.Find("Arcano Lumen");
        if (speaker == null)
        {
            EditorUtility.DisplayDialog(
                "Caixa de Diálogo",
                "Arcano Lumen não foi encontrado na cena.",
                "OK");
            return;
        }

        const string dialoguePath = "Assets/_Project/Data/Lumen_Intro.asset";
        DialogueData dialogue = AssetDatabase.LoadAssetAtPath<DialogueData>(dialoguePath);
        if (dialogue == null || dialogue.lines == null || dialogue.lines.Count == 0)
        {
            EditorUtility.DisplayDialog(
                "Caixa de Diálogo",
                "Lumen_Intro.asset não existe ou está sem falas.",
                "OK");
            return;
        }

        DialogueUI existingDialogueUI = Object.FindAnyObjectByType<DialogueUI>();
        if (existingDialogueUI != null)
        {
            if (!ConfigurarColisaoPersonagem(speaker, "Arcano Lumen"))
                return;
            ConfigurarDialogueTrigger(player, speaker, dialogue);

            Selection.activeGameObject = existingDialogueUI.gameObject;
            EditorSceneManager.MarkSceneDirty(SceneManager.GetActiveScene());
            EditorUtility.DisplayDialog(
                "Caixa de Diálogo",
                "Interação do Arcano Lumen configurada. Aproxime-se e pressione E.",
                "OK");
            return;
        }

        const string tmpSettingsPath = "Assets/TextMesh Pro/Resources/TMP Settings.asset";
        TMP_Settings tmpSettings = AssetDatabase.LoadAssetAtPath<TMP_Settings>(tmpSettingsPath);
        if (tmpSettings == null)
        {
            EditorUtility.DisplayDialog(
                "Caixa de Diálogo",
                "Importe os TMP Essential Resources pelo menu Window > Text Mesh Pro > Import TMP Essential Resources.",
                "OK");
            return;
        }

        TMP_FontAsset defaultFont = TMP_Settings.GetFontAsset();
        if (defaultFont == null)
        {
            EditorUtility.DisplayDialog(
                "Caixa de Diálogo",
                "O TMP Settings não tem uma fonte padrão configurada.",
                "OK");
            return;
        }

        if (!ConfigurarColisaoPersonagem(speaker, "Arcano Lumen"))
            return;

        Canvas canvas = ObterCanvasOverlay();
        GameObject panelObject = new GameObject(
            "DialoguePanel",
            typeof(RectTransform),
            typeof(Image));
        Undo.RegisterCreatedObjectUndo(panelObject, "Criar Painel de Diálogo");
        panelObject.transform.SetParent(canvas.transform, false);

        RectTransform panelRect = panelObject.GetComponent<RectTransform>();
        panelRect.anchorMin = Vector2.zero;
        panelRect.anchorMax = new Vector2(1f, 0f);
        panelRect.pivot = new Vector2(0.5f, 0f);
        panelRect.anchoredPosition = new Vector2(0f, 36f);
        panelRect.sizeDelta = new Vector2(-80f, 240f);

        Image panelImage = panelObject.GetComponent<Image>();
        panelImage.color = new Color(0.025f, 0.045f, 0.09f, 0.92f);
        panelImage.raycastTarget = false;

        TextMeshProUGUI nameText = CriarTextoTMP(
            "NameText",
            panelRect,
            defaultFont,
            32f,
            new Color(0.25f, 0.9f, 1f),
            TextAlignmentOptions.TopLeft,
            FontStyles.Bold);
        RectTransform nameRect = nameText.rectTransform;
        nameRect.anchorMin = new Vector2(0f, 1f);
        nameRect.anchorMax = new Vector2(1f, 1f);
        nameRect.pivot = new Vector2(0f, 1f);
        nameRect.anchoredPosition = new Vector2(32f, -24f);
        nameRect.sizeDelta = new Vector2(-64f, 48f);

        TextMeshProUGUI lineText = CriarTextoTMP(
            "LineText",
            panelRect,
            defaultFont,
            26f,
            Color.white,
            TextAlignmentOptions.TopLeft,
            FontStyles.Normal);
        RectTransform lineRect = lineText.rectTransform;
        lineRect.anchorMin = Vector2.zero;
        lineRect.anchorMax = Vector2.one;
        lineRect.offsetMin = new Vector2(32f, 26f);
        lineRect.offsetMax = new Vector2(-32f, -76f);

        panelObject.SetActive(false);

        GameObject dialogueObject = new GameObject("DialogueUI");
        Undo.RegisterCreatedObjectUndo(dialogueObject, "Criar DialogueUI");
        DialogueUI dialogueUI = Undo.AddComponent<DialogueUI>(dialogueObject);
        Undo.RecordObject(dialogueUI, "Ligar Referências da Caixa de Diálogo");
        dialogueUI.dialoguePanel = panelObject;
        dialogueUI.nameText = nameText;
        dialogueUI.lineText = lineText;
        dialogueUI.playerMovement = playerMovement;
        ConfigurarDialogueTrigger(player, speaker, dialogue);

        Selection.activeGameObject = dialogueObject;
        EditorSceneManager.MarkSceneDirty(SceneManager.GetActiveScene());
    }

    [MenuItem("bip_project/Aula 2/Criar Caixa de Diálogo", true)]
    private static bool PodeCriarCaixaDeDialogo()
    {
        return !EditorApplication.isPlayingOrWillChangePlaymode;
    }

    [MenuItem("bip_project/Aula 2/Adicionar Colisão ao Lumen")]
    private static void AdicionarColisaoAoLumen()
    {
        if (EditorApplication.isPlayingOrWillChangePlaymode)
        {
            EditorUtility.DisplayDialog(
                "Colisão do Lumen",
                "Saia do Play Mode antes de alterar a colisão.",
                "OK");
            return;
        }

        GameObject speaker = GameObject.Find("Arcano Lumen");
        if (speaker == null)
        {
            EditorUtility.DisplayDialog(
                "Colisão do Lumen",
                "Arcano Lumen não foi encontrado na cena.",
                "OK");
            return;
        }

        if (ConfigurarColisaoPersonagem(speaker, "Arcano Lumen"))
            EditorSceneManager.MarkSceneDirty(SceneManager.GetActiveScene());
    }

    [MenuItem("bip_project/Aula 2/Adicionar Colisão ao Lumen", true)]
    private static bool PodeAdicionarColisaoAoLumen()
    {
        return !EditorApplication.isPlayingOrWillChangePlaymode;
    }

    [MenuItem("bip_project/Aula 2/Adicionar Colisão aos Inimigos")]
    private static void AdicionarColisaoAosInimigos()
    {
        if (EditorApplication.isPlayingOrWillChangePlaymode)
        {
            EditorUtility.DisplayDialog(
                "Colisão dos Inimigos",
                "Saia do Play Mode antes de alterar as colisões.",
                "OK");
            return;
        }

        string[] enemyNames = { "Sentinela Rubra", "Imperador Rubro" };
        List<string> missingEnemies = new List<string>();
        bool changedScene = false;

        foreach (string enemyName in enemyNames)
        {
            GameObject enemy = GameObject.Find(enemyName);
            if (enemy == null)
            {
                missingEnemies.Add(enemyName);
                continue;
            }

            if (ConfigurarColisaoPersonagem(enemy, enemyName))
                changedScene = true;
        }

        if (changedScene)
            EditorSceneManager.MarkSceneDirty(SceneManager.GetActiveScene());

        if (missingEnemies.Count > 0)
        {
            EditorUtility.DisplayDialog(
                "Colisão dos Inimigos",
                "Não encontrados na cena: " + string.Join(", ", missingEnemies) + ".",
                "OK");
        }
    }

    [MenuItem("bip_project/Aula 2/Adicionar Colisão aos Inimigos", true)]
    private static bool PodeAdicionarColisaoAosInimigos()
    {
        return !EditorApplication.isPlayingOrWillChangePlaymode;
    }

    [MenuItem("bip_project/Aula 2/Preparar Combate")]
    private static void PrepararCombate()
    {
        if (EditorApplication.isPlayingOrWillChangePlaymode)
        {
            EditorUtility.DisplayDialog(
                "Preparar Combate",
                "Saia do Play Mode antes de preparar o combate.",
                "OK");
            return;
        }

        GameObject player = GameObject.FindWithTag("Player");
        GameObject sentinel = GameObject.Find("Sentinela Rubra");
        GameObject boss = GameObject.Find("Imperador Rubro");
        if (player == null || sentinel == null || boss == null)
        {
            EditorUtility.DisplayDialog(
                "Preparar Combate",
                "A cena precisa conter Bip (tag Player), Sentinela Rubra e Imperador Rubro.",
                "OK");
            return;
        }

        Animator animator = ObterOuCriarAnimatorDoBip(player, "Preparar Combate");
        if (animator == null)
            return;

        if (!GarantirAnimatorAtaque(animator))
            return;
        if (!GarantirLayerEnemy(out int enemyLayer))
            return;

        Material pulseMaterial = GarantirMaterialLightPulse();
        if (pulseMaterial == null)
            return;

        GameObject pulsePrefab = GarantirPrefabLightPulse(pulseMaterial);
        if (pulsePrefab == null)
            return;

        if (!ConfigurarColisaoPersonagem(sentinel, "Sentinela Rubra") ||
            !ConfigurarColisaoPersonagem(boss, "Imperador Rubro"))
            return;

        ConfigurarAlvoInimigo(sentinel, enemyLayer);
        ConfigurarAlvoInimigo(boss, enemyLayer);

        CharacterController characterController = player.GetComponent<CharacterController>();
        float chestHeight = characterController != null
            ? characterController.center.y + characterController.height * 0.55f
            : 1.2f;
        Transform hitPoint = CriarPontoCombate(
            player.transform,
            "HitPoint",
            new Vector3(0f, chestHeight, 1f));
        Transform firePoint = CriarPontoCombate(
            player.transform,
            "FirePoint",
            new Vector3(0f, chestHeight, 0.55f));

        PlayerCombat combat = animator.GetComponent<PlayerCombat>();
        if (combat == null)
            combat = Undo.AddComponent<PlayerCombat>(animator.gameObject);

        Undo.RecordObject(combat, "Configurar combate do Bip");
        combat.animator = animator;
        combat.hitPoint = hitPoint;
        combat.firePoint = firePoint;
        combat.lightPulsePrefab = pulsePrefab;
        combat.enemyLayer = 1 << enemyLayer;
        combat.meleeDamage = 20;
        combat.meleeRadius = 0.8f;
        combat.pulseCooldown = 1f;
        combat.pulseSpeed = 18f;
        EditorUtility.SetDirty(combat);

        Selection.activeGameObject = combat.gameObject;
        EditorSceneManager.MarkSceneDirty(SceneManager.GetActiveScene());
        EditorUtility.DisplayDialog(
            "Preparar Combate",
            "Combate configurado. Salve a cena para manter as alterações.",
            "OK");
    }

    [MenuItem("bip_project/Aula 2/Preparar Combate", true)]
    private static bool PodePrepararCombate()
    {
        return !EditorApplication.isPlayingOrWillChangePlaymode;
    }

    [MenuItem("bip_project/Aula 2/Criar Dummy")]
    private static void CriarDummy()
    {
        if (EditorApplication.isPlayingOrWillChangePlaymode)
        {
            EditorUtility.DisplayDialog(
                "Criar Dummy",
                "Saia do Play Mode antes de criar o Dummy.",
                "OK");
            return;
        }

        GameObject village = GameObject.Find("Zona1_Vila");
        GameObject villageFloor = GameObject.Find("Chao_Vila");
        GameObject player = GameObject.FindWithTag("Player");
        Renderer floorRenderer = villageFloor != null
            ? villageFloor.GetComponent<Renderer>()
            : null;

        if (village == null || player == null || floorRenderer == null)
        {
            EditorUtility.DisplayDialog(
                "Criar Dummy",
                "A cena precisa conter Zona1_Vila, Chao_Vila com Renderer e Bip com tag Player.",
                "OK");
            return;
        }

        Animator animator = ObterOuCriarAnimatorDoBip(player, "Criar Dummy");
        if (animator == null)
            return;

        if (!GarantirAnimatorAtaque(animator))
            return;

        if (!GarantirLayerEnemy(out int enemyLayer))
            return;

        Transform existingDummy = village.transform.Find("Dummy");
        if (existingDummy != null &&
            (existingDummy.GetComponent<MeshFilter>() == null ||
             existingDummy.GetComponent<MeshRenderer>() == null))
        {
            EditorUtility.DisplayDialog(
                "Criar Dummy",
                "O objeto Dummy já existe, mas não possui a malha de uma cápsula.",
                "OK");
            return;
        }

        GameObject dummy;
        if (existingDummy == null)
        {
            dummy = GameObject.CreatePrimitive(PrimitiveType.Capsule);
            dummy.name = "Dummy";
            Undo.RegisterCreatedObjectUndo(dummy, "Criar Dummy");
            Undo.SetTransformParent(dummy.transform, village.transform, "Posicionar Dummy na Vila");
        }
        else
        {
            dummy = existingDummy.gameObject;
        }

        Bounds floorBounds = floorRenderer.bounds;
        Vector3 spawnPosition = player.transform.position + player.transform.forward * 1.5f;
        spawnPosition.x = Mathf.Clamp(spawnPosition.x, floorBounds.min.x + 0.6f, floorBounds.max.x - 0.6f);
        spawnPosition.z = Mathf.Clamp(spawnPosition.z, floorBounds.min.z + 0.6f, floorBounds.max.z - 0.6f);
        spawnPosition.y = floorBounds.max.y + 1f;

        Undo.RecordObject(dummy.transform, "Posicionar Dummy na Vila");
        dummy.transform.position = spawnPosition;
        dummy.transform.rotation = Quaternion.identity;
        dummy.transform.localScale = Vector3.one;

        CapsuleCollider capsule = dummy.GetComponent<CapsuleCollider>();
        if (capsule == null)
            capsule = Undo.AddComponent<CapsuleCollider>(dummy);
        Undo.RecordObject(capsule, "Configurar collider do Dummy");
        capsule.direction = 1;
        capsule.center = Vector3.zero;
        capsule.radius = 0.5f;
        capsule.height = 2f;
        capsule.isTrigger = false;

        Undo.RecordObject(dummy, "Definir layer Enemy do Dummy");
        dummy.layer = enemyLayer;

        Health health = dummy.GetComponent<Health>();
        if (health == null)
            health = Undo.AddComponent<Health>(dummy);
        Undo.RecordObject(health, "Configurar vida do Dummy");
        health.maxHealth = 60;
        health.invulnerable = false;

        DisableOnDeath disableOnDeath = dummy.GetComponent<DisableOnDeath>();
        if (disableOnDeath == null)
            disableOnDeath = Undo.AddComponent<DisableOnDeath>(dummy);

        PlayerCombat combat = animator.GetComponent<PlayerCombat>();
        if (combat == null)
            combat = Undo.AddComponent<PlayerCombat>(animator.gameObject);

        Undo.RecordObject(combat, "Configurar ataque do Bip");
        combat.animator = animator;
        if (combat.hitPoint == null)
        {
            CharacterController characterController = player.GetComponent<CharacterController>();
            float chestHeight = characterController != null
                ? characterController.center.y + characterController.height * 0.55f
                : 1.2f;
            combat.hitPoint = CriarPontoCombate(
                player.transform,
                "HitPoint",
                new Vector3(0f, chestHeight, 1f));
        }
        combat.enemyLayer = 1 << enemyLayer;
        combat.meleeDamage = 20;
        combat.meleeRadius = 0.8f;

        dummy.SetActive(true);
        EditorUtility.SetDirty(dummy);
        EditorUtility.SetDirty(health);
        EditorUtility.SetDirty(disableOnDeath);
        EditorUtility.SetDirty(combat);
        Selection.activeGameObject = dummy;
        EditorSceneManager.MarkSceneDirty(SceneManager.GetActiveScene());
        EditorUtility.DisplayDialog(
            "Criar Dummy",
            "Dummy criado na Vila com Health 60. O Animator do Bip também foi configurado para o ataque. Salve a cena.",
            "OK");
    }

    [MenuItem("bip_project/Aula 2/Criar Dummy", true)]
    private static bool PodeCriarDummy()
    {
        return !EditorApplication.isPlayingOrWillChangePlaymode;
    }

    private static Animator ObterOuCriarAnimatorDoBip(GameObject player, string menuTitle)
    {
        Animator animator = player.GetComponentInChildren<Animator>(true);
        if (animator == null)
        {
            AnimatorController controller = AssetDatabase.LoadAssetAtPath<AnimatorController>(
                "Assets/_Project/Art/Characters/Bip.controller");
            if (controller == null)
            {
                EditorUtility.DisplayDialog(
                    menuTitle,
                    "O Bip não possui Animator e o controller Bip.controller não foi encontrado.",
                    "OK");
                return null;
            }

            animator = Undo.AddComponent<Animator>(player);
            animator.runtimeAnimatorController = controller;
            EditorUtility.SetDirty(animator);
        }

        PlayerMovement movement = player.GetComponent<PlayerMovement>();
        if (movement != null && movement.animator != animator)
        {
            Undo.RecordObject(movement, "Vincular Animator do Bip");
            movement.animator = animator;
            EditorUtility.SetDirty(movement);
        }

        return animator;
    }

    private static bool GarantirTriggerAttack(Animator animator)
    {
        AnimatorController controller = ObterAnimatorController(animator);
        if (controller == null)
        {
            EditorUtility.DisplayDialog(
                "Preparar Combate",
                "O Animator do Bip precisa usar um Animator Controller editável.",
                "OK");
            return false;
        }

        foreach (AnimatorControllerParameter parameter in controller.parameters)
        {
            if (parameter.name != "Attack")
                continue;

            if (parameter.type == AnimatorControllerParameterType.Trigger)
                return true;

            EditorUtility.DisplayDialog(
                "Preparar Combate",
                "O parâmetro Attack já existe, mas não é do tipo Trigger.",
                "OK");
            return false;
        }

        Undo.RecordObject(controller, "Adicionar trigger Attack");
        controller.AddParameter("Attack", AnimatorControllerParameterType.Trigger);
        EditorUtility.SetDirty(controller);
        AssetDatabase.SaveAssets();
        return true;
    }

    private static bool GarantirAnimatorAtaque(Animator animator)
    {
        if (!GarantirTriggerAttack(animator))
            return false;

        AnimatorController controller = ObterAnimatorController(animator);
        AnimationClip attackClip = GarantirClipAtaque(animator.transform);
        if (controller == null || attackClip == null)
            return false;

        AnimatorControllerLayer[] layers = controller.layers;
        if (layers.Length == 0 || layers[0].stateMachine == null)
        {
            EditorUtility.DisplayDialog(
                "Configurar Ataque",
                "O Animator Controller do Bip não possui uma State Machine.",
                "OK");
            return false;
        }

        AnimatorStateMachine stateMachine = layers[0].stateMachine;
        AnimatorState defaultState = stateMachine.defaultState;
        AnimatorState attackState = null;
        foreach (ChildAnimatorState childState in stateMachine.states)
        {
            if (childState.state.name == "Attack")
                attackState = childState.state;
            else if (defaultState == null)
                defaultState = childState.state;
        }

        if (defaultState == null || defaultState == attackState)
        {
            EditorUtility.DisplayDialog(
                "Configurar Ataque",
                "O Animator Controller precisa de um estado padrão diferente de Attack.",
                "OK");
            return false;
        }

        Undo.RecordObject(controller, "Configurar estado Attack");
        Undo.RecordObject(stateMachine, "Configurar transição Any State para Attack");
        if (attackState == null)
            attackState = stateMachine.AddState("Attack", new Vector3(300f, 0f, 0f));

        Undo.RecordObject(attackState, "Configurar clipe Attack");
        attackState.motion = attackClip;

        AnimatorStateTransition attackTransition = null;
        foreach (AnimatorStateTransition transition in stateMachine.anyStateTransitions)
        {
            if (transition.destinationState == attackState)
            {
                attackTransition = transition;
                break;
            }
        }

        if (attackTransition == null)
            attackTransition = stateMachine.AddAnyStateTransition(attackState);

        Undo.RecordObject(attackTransition, "Configurar condição do trigger Attack");
        attackTransition.hasExitTime = false;
        attackTransition.duration = 0.05f;
        bool hasAttackCondition = false;
        foreach (AnimatorCondition condition in attackTransition.conditions)
        {
            if (condition.parameter == "Attack" && condition.mode == AnimatorConditionMode.If)
            {
                hasAttackCondition = true;
                break;
            }
        }
        if (!hasAttackCondition)
            attackTransition.AddCondition(AnimatorConditionMode.If, 0f, "Attack");

        AnimatorStateTransition returnTransition = null;
        foreach (AnimatorStateTransition transition in attackState.transitions)
        {
            if (transition.destinationState == defaultState)
            {
                returnTransition = transition;
                break;
            }
        }

        if (returnTransition == null)
            returnTransition = attackState.AddTransition(defaultState);

        Undo.RecordObject(returnTransition, "Configurar retorno do estado Attack");
        returnTransition.hasExitTime = true;
        returnTransition.exitTime = 1f;
        returnTransition.duration = 0.05f;

        EditorUtility.SetDirty(controller);
        AssetDatabase.SaveAssets();
        return true;
    }

    private static AnimatorController ObterAnimatorController(Animator animator)
    {
        RuntimeAnimatorController runtimeController = animator.runtimeAnimatorController;
        AnimatorController controller = runtimeController as AnimatorController;
        if (controller == null && runtimeController is AnimatorOverrideController overrideController)
            controller = overrideController.runtimeAnimatorController as AnimatorController;

        if (controller == null && runtimeController == null)
        {
            controller = AssetDatabase.LoadAssetAtPath<AnimatorController>(
                "Assets/_Project/Art/Characters/Bip.controller");
            if (controller != null)
            {
                Undo.RecordObject(animator, "Atribuir Animator Controller do Bip");
                animator.runtimeAnimatorController = controller;
                EditorUtility.SetDirty(animator);
            }
        }

        return controller;
    }

    private static AnimationClip GarantirClipAtaque(Transform animationTarget)
    {
        const string folderPath = "Assets/_Project/Animations";
        const string clipPath = folderPath + "/Bip_Attack_Placeholder.anim";

        if (!AssetDatabase.IsValidFolder(folderPath))
            AssetDatabase.CreateFolder("Assets/_Project", "Animations");

        AnimationClip clip = AssetDatabase.LoadAssetAtPath<AnimationClip>(clipPath);
        if (clip == null)
        {
            if (AssetDatabase.LoadMainAssetAtPath(clipPath) != null)
            {
                EditorUtility.DisplayDialog(
                    "Configurar Ataque",
                    "Já existe um asset em Bip_Attack_Placeholder.anim, mas ele não é um AnimationClip.",
                    "OK");
                return null;
            }

            clip = new AnimationClip();
            clip.name = "Bip_Attack_Placeholder";
            AssetDatabase.CreateAsset(clip, clipPath);
        }
        else
        {
            Undo.RecordObject(clip, "Atualizar clipe placeholder de ataque");
        }

        clip.frameRate = 30f;
        float baseAngle = animationTarget.localEulerAngles.x;
        AnimationCurve leanCurve = new AnimationCurve(
            new Keyframe(0f, baseAngle),
            new Keyframe(0.1f, baseAngle + 25f),
            new Keyframe(0.25f, baseAngle));
        EditorCurveBinding leanBinding = EditorCurveBinding.FloatCurve(
            string.Empty,
            typeof(Transform),
            "localEulerAnglesRaw.x");
        AnimationUtility.SetEditorCurve(clip, leanBinding, leanCurve);

        AnimationClipSettings clipSettings = AnimationUtility.GetAnimationClipSettings(clip);
        clipSettings.loopTime = false;
        AnimationUtility.SetAnimationClipSettings(clip, clipSettings);
        AnimationUtility.SetAnimationEvents(clip, new[]
        {
            new AnimationEvent
            {
                functionName = "DealMeleeDamage",
                time = 0.1f
            }
        });

        EditorUtility.SetDirty(clip);
        AssetDatabase.SaveAssets();
        return clip;
    }

    private static bool GarantirLayerEnemy(out int enemyLayer)
    {
        enemyLayer = LayerMask.NameToLayer("Enemy");
        if (enemyLayer >= 0)
            return true;

        UnityEngine.Object[] tagManagers =
            AssetDatabase.LoadAllAssetsAtPath("ProjectSettings/TagManager.asset");
        if (tagManagers.Length == 0)
        {
            EditorUtility.DisplayDialog(
                "Preparar Combate",
                "Não foi possível carregar ProjectSettings/TagManager.asset.",
                "OK");
            return false;
        }

        SerializedObject tagManager = new SerializedObject(tagManagers[0]);
        SerializedProperty layers = tagManager.FindProperty("layers");
        if (layers == null)
        {
            EditorUtility.DisplayDialog(
                "Preparar Combate",
                "Não foi possível localizar as layers do projeto.",
                "OK");
            return false;
        }

        for (int i = 0; i < layers.arraySize; i++)
        {
            if (layers.GetArrayElementAtIndex(i).stringValue == "Enemy")
            {
                enemyLayer = i;
                return true;
            }
        }

        for (int i = 8; i < layers.arraySize; i++)
        {
            SerializedProperty layer = layers.GetArrayElementAtIndex(i);
            if (!string.IsNullOrEmpty(layer.stringValue))
                continue;

            Undo.RecordObject(tagManagers[0], "Criar layer Enemy");
            layer.stringValue = "Enemy";
            tagManager.ApplyModifiedProperties();
            EditorUtility.SetDirty(tagManagers[0]);
            AssetDatabase.SaveAssets();
            enemyLayer = i;
            return true;
        }

        EditorUtility.DisplayDialog(
            "Preparar Combate",
            "Não há slots de layer disponíveis para criar Enemy.",
            "OK");
        return false;
    }

    private static Material GarantirMaterialLightPulse()
    {
        const string materialPath = "Assets/_Project/Materials/LightPulse.mat";
        Shader shader = Shader.Find("Universal Render Pipeline/Lit");
        if (shader == null)
        {
            EditorUtility.DisplayDialog(
                "Preparar Combate",
                "O shader Universal Render Pipeline/Lit não foi encontrado.",
                "OK");
            return null;
        }

        Material material = AssetDatabase.LoadAssetAtPath<Material>(materialPath);
        if (material == null)
        {
            if (AssetDatabase.LoadMainAssetAtPath(materialPath) != null)
            {
                EditorUtility.DisplayDialog(
                    "Preparar Combate",
                    "Já existe um asset em LightPulse.mat, mas ele não é um Material.",
                    "OK");
                return null;
            }

            material = new Material(shader);
            material.name = "LightPulse";
            AssetDatabase.CreateAsset(material, materialPath);
        }
        else
        {
            Undo.RecordObject(material, "Configurar material LightPulse");
            material.shader = shader;
        }

        material.SetColor("_BaseColor", Color.cyan);
        material.EnableKeyword("_EMISSION");
        material.SetColor("_EmissionColor", Color.cyan * 3f);
        EditorUtility.SetDirty(material);
        AssetDatabase.SaveAssets();
        return material;
    }

    private static GameObject GarantirPrefabLightPulse(Material material)
    {
        const string prefabPath = "Assets/_Project/Prefabs/LightPulse.prefab";
        UnityEngine.Object existingAsset = AssetDatabase.LoadMainAssetAtPath(prefabPath);
        bool isExistingPrefab = existingAsset != null;
        if (isExistingPrefab && !(existingAsset is GameObject))
        {
            EditorUtility.DisplayDialog(
                "Preparar Combate",
                "Já existe um asset em LightPulse.prefab, mas ele não é um prefab de GameObject.",
                "OK");
            return null;
        }

        GameObject pulse = isExistingPrefab
            ? PrefabUtility.LoadPrefabContents(prefabPath)
            : GameObject.CreatePrimitive(PrimitiveType.Sphere);
        if (pulse == null)
        {
            EditorUtility.DisplayDialog(
                "Preparar Combate",
                "Não foi possível carregar ou criar o prefab LightPulse.",
                "OK");
            return null;
        }

        pulse.name = "LightPulse";
        pulse.transform.localScale = Vector3.one * 0.4f;

        SphereCollider sphereCollider = pulse.GetComponent<SphereCollider>();
        if (sphereCollider == null)
            sphereCollider = pulse.AddComponent<SphereCollider>();
        sphereCollider.isTrigger = true;

        Rigidbody body = pulse.GetComponent<Rigidbody>();
        if (body == null)
            body = pulse.AddComponent<Rigidbody>();
        body.useGravity = false;
        body.isKinematic = false;
        body.linearDamping = 0f;
        body.angularDamping = 0f;
        body.collisionDetectionMode = CollisionDetectionMode.ContinuousDynamic;

        LightPulse lightPulse = pulse.GetComponent<LightPulse>();
        if (lightPulse == null)
            lightPulse = pulse.AddComponent<LightPulse>();
        lightPulse.damage = 15;
        lightPulse.lifetime = 3f;

        MeshRenderer meshRenderer = pulse.GetComponent<MeshRenderer>();
        if (meshRenderer == null)
        {
            if (isExistingPrefab)
                PrefabUtility.UnloadPrefabContents(pulse);
            else
                Object.DestroyImmediate(pulse);

            EditorUtility.DisplayDialog(
                "Preparar Combate",
                "O objeto LightPulse precisa ter MeshRenderer.",
                "OK");
            return null;
        }
        meshRenderer.sharedMaterial = material;

        GameObject savedPrefab = PrefabUtility.SaveAsPrefabAsset(pulse, prefabPath);
        if (isExistingPrefab)
            PrefabUtility.UnloadPrefabContents(pulse);
        else
            Object.DestroyImmediate(pulse);

        if (savedPrefab == null)
        {
            EditorUtility.DisplayDialog(
                "Preparar Combate",
                "Não foi possível salvar Assets/_Project/Prefabs/LightPulse.prefab.",
                "OK");
            return null;
        }

        AssetDatabase.SaveAssets();
        return AssetDatabase.LoadAssetAtPath<GameObject>(prefabPath);
    }

    private static void ConfigurarAlvoInimigo(GameObject enemy, int enemyLayer)
    {
        foreach (Transform child in enemy.GetComponentsInChildren<Transform>(true))
        {
            if (child.gameObject.layer == enemyLayer)
                continue;

            Undo.RecordObject(child.gameObject, "Definir layer Enemy");
            child.gameObject.layer = enemyLayer;
            EditorUtility.SetDirty(child.gameObject);
        }

        if (enemy.GetComponent<Health>() == null)
            Undo.AddComponent<Health>(enemy);
    }

    private static Transform CriarPontoCombate(Transform parent, string pointName, Vector3 localPosition)
    {
        Transform point = parent.Find(pointName);
        if (point == null)
        {
            GameObject pointObject = new GameObject(pointName);
            Undo.RegisterCreatedObjectUndo(pointObject, "Criar " + pointName);
            pointObject.transform.SetParent(parent, false);
            point = pointObject.transform;
        }

        Undo.RecordObject(point, "Posicionar " + pointName);
        point.localPosition = localPosition;
        point.localRotation = Quaternion.identity;
        point.localScale = Vector3.one;
        EditorUtility.SetDirty(point);
        return point;
    }

    private static void ConfigurarDialogueTrigger(
        GameObject player,
        GameObject speaker,
        DialogueData dialogue)
    {
        DialogueTrigger trigger = speaker.GetComponent<DialogueTrigger>();
        if (trigger == null)
            trigger = Undo.AddComponent<DialogueTrigger>(speaker);

        Undo.RecordObject(trigger, "Ligar Interação do Arcano Lumen");
        trigger.dialogueData = dialogue;
        trigger.player = player.transform;
        EditorUtility.SetDirty(trigger);
    }

    private static bool ConfigurarColisaoPersonagem(GameObject character, string characterName)
    {
        Renderer[] renderers = character.GetComponentsInChildren<Renderer>();
        if (renderers.Length == 0)
        {
            EditorUtility.DisplayDialog(
                "Colisão do " + characterName,
                "Nenhum Renderer foi encontrado para dimensionar o collider.",
                "OK");
            return false;
        }

        Bounds bounds = renderers[0].bounds;
        for (int i = 1; i < renderers.Length; i++)
            bounds.Encapsulate(renderers[i].bounds);

        Vector3 scale = character.transform.lossyScale;
        float verticalScale = Mathf.Abs(scale.y);
        float horizontalScale = Mathf.Max(Mathf.Abs(scale.x), Mathf.Abs(scale.z));
        if (verticalScale <= 0.0001f || horizontalScale <= 0.0001f)
        {
            EditorUtility.DisplayDialog(
                "Colisão do " + characterName,
                "A escala não permite criar um collider válido.",
                "OK");
            return false;
        }

        float worldHeight = Mathf.Max(bounds.size.y * 0.9f, 0.2f);
        float worldRadius = Mathf.Max(
            0.05f,
            Mathf.Min(Mathf.Max(bounds.extents.x, bounds.extents.z) * 0.8f, worldHeight * 0.25f));
        worldHeight = Mathf.Max(worldHeight, worldRadius * 2f);

        Vector3 worldCenter = bounds.center;
        worldCenter.y = bounds.min.y + worldHeight * 0.5f;

        CapsuleCollider collider = character.GetComponent<CapsuleCollider>();
        if (collider == null)
            collider = Undo.AddComponent<CapsuleCollider>(character);

        Undo.RecordObject(collider, "Adicionar Colisão a " + characterName);
        collider.direction = 1;
        collider.center = character.transform.InverseTransformPoint(worldCenter);
        collider.height = worldHeight / verticalScale;
        collider.radius = worldRadius / horizontalScale;
        collider.isTrigger = false;
        collider.enabled = true;
        EditorUtility.SetDirty(collider);
        return true;
    }

    private static Canvas ObterCanvasOverlay()
    {
        Canvas[] canvases = Object.FindObjectsByType<Canvas>();
        foreach (Canvas existingCanvas in canvases)
        {
            if (existingCanvas.renderMode == RenderMode.ScreenSpaceOverlay)
                return existingCanvas;
        }

        GameObject canvasObject = new GameObject(
            "Dialogue Canvas",
            typeof(RectTransform),
            typeof(Canvas),
            typeof(CanvasScaler),
            typeof(GraphicRaycaster));
        Undo.RegisterCreatedObjectUndo(canvasObject, "Criar Canvas de Diálogo");

        Canvas canvas = canvasObject.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;

        CanvasScaler scaler = canvasObject.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920f, 1080f);
        scaler.matchWidthOrHeight = 0.5f;

        return canvas;
    }

    private static TextMeshProUGUI CriarTextoTMP(
        string objectName,
        Transform parent,
        TMP_FontAsset font,
        float fontSize,
        Color color,
        TextAlignmentOptions alignment,
        FontStyles style)
    {
        GameObject textObject = new GameObject(
            objectName,
            typeof(RectTransform),
            typeof(CanvasRenderer),
            typeof(TextMeshProUGUI));
        Undo.RegisterCreatedObjectUndo(textObject, "Criar " + objectName);
        textObject.transform.SetParent(parent, false);

        TextMeshProUGUI text = textObject.GetComponent<TextMeshProUGUI>();
        text.font = font;
        text.fontSize = fontSize;
        text.color = color;
        text.alignment = alignment;
        text.fontStyle = style;
        text.raycastTarget = false;
        return text;
    }

    private static RectTransform CriarRectTransform(string objectName, Transform parent)
    {
        GameObject child = new GameObject(objectName, typeof(RectTransform));
        Undo.RegisterCreatedObjectUndo(child, "Criar " + objectName);
        child.transform.SetParent(parent, false);
        return child.GetComponent<RectTransform>();
    }
}

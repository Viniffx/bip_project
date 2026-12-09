using System;
using System.IO;
using Unity.AI.Navigation;
using Unity.AI.Navigation.Editor;
using UnityEditor;
using UnityEditor.Animations;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.SceneManagement;

public static class Aula4Setup
{
    private const string PrefabsFolder = "Assets/_Project/Prefabs";
    private const string MaterialsFolder = "Assets/_Project/Materials";
    private const string AnimationsFolder = "Assets/_Project/Animations";
    private const string SpikePrefabPath = PrefabsFolder + "/SpikeMarker.prefab";
    private const string CorePrefabPath = PrefabsFolder + "/Nucleo.prefab";
    private const string SentinelPrefabPath = PrefabsFolder + "/Sentinela.prefab";
    private const string SpikeMaterialPath = MaterialsFolder + "/BossSpike.mat";
    private const string CoreMaterialPath = MaterialsFolder + "/BossCore.mat";
    private const string BossControllerPath = AnimationsFolder + "/Boss.controller";
    private static readonly string[] BossTriggers =
    {
        "Awaken",
        "Strike",
        "Charge",
        "Stunned",
        "Roar",
        "Slam",
        "Summon",
        "Death"
    };

    [MenuItem("bip_project/Aula 4/Montar Boss")]
    private static void MontarBoss()
    {
        if (EditorApplication.isPlayingOrWillChangePlaymode)
        {
            MostrarErro("Saia do Play Mode antes de montar o boss.");
            return;
        }

        Scene scene = SceneManager.GetActiveScene();
        GameObject boss = Selection.activeGameObject;
        if (!scene.IsValid() || !scene.isLoaded ||
            boss == null || boss.scene != scene || EditorUtility.IsPersistent(boss))
        {
            MostrarErro("Selecione o objeto do boss na cena ativa.");
            return;
        }

        GameObject player = EncontrarNaCena(scene, "Bip");
        GameObject arenaObject = EncontrarNaCena(scene, "Arena_Circular");
        Transform arena = arenaObject != null ? arenaObject.transform : null;
        GameObject sentinelSource = EncontrarNaCena(scene, "Sentinela_A");
        if (player == null || arena == null)
        {
            MostrarErro("A cena precisa conter Bip e Arena_Circular.");
            return;
        }

        if (AssetDatabase.LoadAssetAtPath<GameObject>(SentinelPrefabPath) == null &&
            sentinelSource == null)
        {
            MostrarErro(
                "Não encontrei o prefab Sentinela nem o objeto Sentinela_A para criar o prefab.");
            return;
        }

        Renderer arenaRenderer = arena.GetComponent<Renderer>();
        Collider arenaCollider = arena.GetComponent<Collider>();
        if (arenaRenderer == null && arenaCollider == null)
        {
            MostrarErro("Arena_Circular precisa ter Renderer ou Collider para posicionar os SummonPoints.");
            return;
        }

        Shader shader = Shader.Find("Universal Render Pipeline/Lit");
        if (shader == null)
            shader = Shader.Find("Standard");
        if (shader == null)
        {
            MostrarErro("Não encontrei um shader compatível para os materiais do boss.");
            return;
        }

        if (!CriarPastasNecessarias())
        {
            MostrarErro("Não foi possível preparar as pastas de assets do boss.");
            return;
        }

        Material spikeMaterial = ObterOuCriarMaterial(
            SpikeMaterialPath,
            "BossSpike",
            shader,
            new Color(0.85f, 0.08f, 0.08f),
            false);
        Material coreMaterial = ObterOuCriarMaterial(
            CoreMaterialPath,
            "BossCore",
            shader,
            Color.cyan,
            true);
        if (spikeMaterial == null || coreMaterial == null)
        {
            MostrarErro("Não foi possível criar ou carregar os materiais do boss.");
            return;
        }

        GameObject spikePrefab = ObterOuCriarSpikePrefab(spikeMaterial);
        GameObject corePrefab = ObterOuCriarCorePrefab(coreMaterial);
        GameObject sentinelPrefab = ObterOuCriarSentinela(sentinelSource);
        if (spikePrefab == null || corePrefab == null || sentinelPrefab == null)
        {
            MostrarErro("Não foi possível criar ou carregar todos os prefabs do boss.");
            return;
        }

        Animator animator = boss.GetComponent<Animator>();
        if (animator == null)
            animator = boss.GetComponentInChildren<Animator>(true);

        string modelPath = EncontrarModeloBoss(boss, animator);
        AnimatorController animatorController = ObterOuCriarAnimatorController(modelPath);
        if (animatorController == null)
        {
            MostrarErro("Não foi possível criar ou carregar Boss.controller.");
            return;
        }

        Undo.IncrementCurrentGroup();
        int undoGroup = Undo.GetCurrentGroup();
        Undo.SetCurrentGroupName("Montar Boss");

        if (animator == null)
            animator = Undo.AddComponent<Animator>(boss);
        Undo.RecordObject(animator, "Configurar Animator do Boss");
        animator.runtimeAnimatorController = animatorController;
        EditorUtility.SetDirty(animator);
        PrefabUtility.RecordPrefabInstancePropertyModifications(animator);

        NavMeshAgent agent = boss.GetComponent<NavMeshAgent>();
        if (agent == null)
            agent = Undo.AddComponent<NavMeshAgent>(boss);
        Undo.RecordObject(agent, "Configurar NavMeshAgent do Boss");
        agent.enabled = true;
        agent.speed = 3.5f;
        EditorUtility.SetDirty(agent);
        PrefabUtility.RecordPrefabInstancePropertyModifications(agent);

        Health health = boss.GetComponent<Health>();
        if (health == null)
            health = Undo.AddComponent<Health>(boss);
        Undo.RecordObject(health, "Configurar Health do Boss");
        health.maxHealth = 500;
        health.damageMultiplier = 1f;
        health.invulnerable = false;
        EditorUtility.SetDirty(health);
        PrefabUtility.RecordPrefabInstancePropertyModifications(health);

        CapsuleCollider capsule = boss.GetComponent<CapsuleCollider>();
        if (capsule == null)
            capsule = Undo.AddComponent<CapsuleCollider>(boss);
        Undo.RecordObject(capsule, "Configurar CapsuleCollider do Boss");
        capsule.enabled = true;
        EditorUtility.SetDirty(capsule);
        PrefabUtility.RecordPrefabInstancePropertyModifications(capsule);

        Transform[] summonPoints = CriarSummonPoints(arena, arenaRenderer, arenaCollider);
        BossController bossController = boss.GetComponent<BossController>();
        if (bossController == null)
            bossController = Undo.AddComponent<BossController>(boss);
        Undo.RecordObject(bossController, "Configurar BossController");
        bossController.animator = animator;
        bossController.health = health;
        bossController.navMeshAgent = agent;
        bossController.player = player.transform;
        bossController.spikePrefab = spikePrefab;
        bossController.guardPrefab = sentinelPrefab;
        bossController.corePrefab = corePrefab;
        bossController.summonPoints = summonPoints;
        EditorUtility.SetDirty(bossController);
        PrefabUtility.RecordPrefabInstancePropertyModifications(bossController);

        NavMeshSurface surface = PrepararNavMesh(scene);
        if (surface == null)
        {
            Undo.RevertAllDownToGroup(undoGroup);
            MostrarErro("Não foi possível preparar a NavMeshSurface da cena.");
            return;
        }

        EditorSceneManager.MarkSceneDirty(scene);
        Selection.activeGameObject = boss;
        AssetDatabase.SaveAssets();
        Undo.CollapseUndoOperations(undoGroup);

        NavMeshAssetManager.instance.StartBakingSurfaces(
            new UnityEngine.Object[] { surface });

        Debug.Log(
            $"Boss configurado em {boss.name}. Animator: {modelPath}. Bake da NavMesh iniciado; aguarde a conclusão e salve a cena.",
            boss);
    }

    [MenuItem("bip_project/Aula 4/Montar Boss", true)]
    private static bool PodeMontarBoss()
    {
        return !EditorApplication.isPlayingOrWillChangePlaymode &&
               Selection.activeGameObject != null &&
               !EditorUtility.IsPersistent(Selection.activeGameObject);
    }

    [MenuItem("bip_project/Aula 4/Corrigir Imperador Rubro")]
    private static void CorrigirImperadorRubro()
    {
        if (EditorApplication.isPlayingOrWillChangePlaymode)
        {
            MostrarErro("Saia do Play Mode antes de corrigir o Imperador Rubro.");
            return;
        }

        Scene scene = SceneManager.GetActiveScene();
        GameObject boss = EncontrarNaCena(scene, "Imperador Rubro");
        GameObject player = EncontrarNaCena(scene, "Bip");
        if (!scene.IsValid() || !scene.isLoaded || boss == null || player == null)
        {
            MostrarErro("A cena ativa precisa conter Bip e Imperador Rubro.");
            return;
        }

        int enemyLayer = LayerMask.NameToLayer("Enemy");
        BossController bossController = boss.GetComponent<BossController>();
        Health health = boss.GetComponent<Health>();
        NavMeshAgent agent = boss.GetComponent<NavMeshAgent>();
        Animator animator = boss.GetComponent<Animator>();
        if (enemyLayer < 0 || bossController == null || health == null ||
            agent == null || animator == null ||
            player.GetComponent<PlayerMovement>() == null)
        {
            MostrarErro("Confira a layer Enemy e os componentes de Bip e Imperador Rubro antes de corrigir a cena.");
            return;
        }

        AnimatorController bossAnimator =
            AssetDatabase.LoadAssetAtPath<AnimatorController>(BossControllerPath);
        if (bossAnimator == null)
        {
            MostrarErro("Assets/_Project/Animations/Boss.controller nao foi encontrado.");
            return;
        }

        Undo.IncrementCurrentGroup();
        int undoGroup = Undo.GetCurrentGroup();
        Undo.SetCurrentGroupName("Corrigir Imperador Rubro");

        PlayerMovement[] playerMovements = boss.GetComponentsInChildren<PlayerMovement>(true);
        foreach (PlayerMovement movement in playerMovements)
            Undo.DestroyObjectImmediate(movement);

        CharacterController[] characterControllers =
            boss.GetComponentsInChildren<CharacterController>(true);
        foreach (CharacterController characterController in characterControllers)
            Undo.DestroyObjectImmediate(characterController);

        Undo.RecordObject(boss, "Definir tag Enemy no Imperador Rubro");
        boss.tag = "Enemy";
        EditorUtility.SetDirty(boss);
        PrefabUtility.RecordPrefabInstancePropertyModifications(boss);

        foreach (Transform child in boss.GetComponentsInChildren<Transform>(true))
        {
            GameObject target = child.gameObject;
            if (target.layer == enemyLayer)
                continue;

            Undo.RecordObject(target, "Definir layer Enemy no Imperador Rubro");
            target.layer = enemyLayer;
            EditorUtility.SetDirty(target);
            PrefabUtility.RecordPrefabInstancePropertyModifications(target);
        }

        Undo.RecordObject(animator, "Configurar Animator do Imperador Rubro");
        animator.runtimeAnimatorController = bossAnimator;
        animator.applyRootMotion = false;
        EditorUtility.SetDirty(animator);
        PrefabUtility.RecordPrefabInstancePropertyModifications(animator);

        Undo.RecordObject(bossController, "Ligar referências do Imperador Rubro");
        bossController.animator = animator;
        bossController.health = health;
        bossController.navMeshAgent = agent;
        bossController.player = player.transform;
        bossController.wakeUp = false;
        EditorUtility.SetDirty(bossController);
        PrefabUtility.RecordPrefabInstancePropertyModifications(bossController);

        EditorSceneManager.MarkSceneDirty(scene);
        Selection.activeGameObject = boss;
        Undo.CollapseUndoOperations(undoGroup);

        EditorUtility.DisplayDialog(
            "Corrigir Imperador Rubro",
            $"Removidos {playerMovements.Length} PlayerMovement e {characterControllers.Length} CharacterController do boss. Tag e layer Enemy e referências atualizadas. Salve a cena.",
            "OK");
    }

    [MenuItem("bip_project/Aula 4/Corrigir Imperador Rubro", true)]
    private static bool PodeCorrigirImperadorRubro()
    {
        return !EditorApplication.isPlayingOrWillChangePlaymode &&
               SceneManager.GetActiveScene().IsValid() &&
               SceneManager.GetActiveScene().isLoaded;
    }

    private static Transform[] CriarSummonPoints(
        Transform arena,
        Renderer arenaRenderer,
        Collider arenaCollider)
    {
        Bounds bounds = arenaRenderer != null ? arenaRenderer.bounds : arenaCollider.bounds;
        float offset = Mathf.Min(bounds.extents.x * 0.4f, 6f);
        if (offset < 1f)
            offset = 2f;

        float pointY = bounds.max.y + 0.05f;
        Vector3[] positions =
        {
            new Vector3(bounds.center.x - offset, pointY, bounds.center.z),
            new Vector3(bounds.center.x + offset, pointY, bounds.center.z)
        };
        string[] names = { "SummonPoint_01", "SummonPoint_02" };
        Transform[] points = new Transform[names.Length];

        for (int i = 0; i < names.Length; i++)
        {
            Transform point = arena.Find(names[i]);
            if (point == null)
            {
                GameObject pointObject = new GameObject(names[i]);
                Undo.RegisterCreatedObjectUndo(pointObject, "Criar " + names[i]);
                Undo.SetTransformParent(pointObject.transform, arena, "Organizar " + names[i]);
                point = pointObject.transform;
            }
            else
            {
                Undo.RecordObject(point, "Posicionar " + names[i]);
            }

            point.position = positions[i];
            point.rotation = Quaternion.identity;
            point.localScale = Vector3.one;
            EditorUtility.SetDirty(point.gameObject);
            PrefabUtility.RecordPrefabInstancePropertyModifications(point);
            points[i] = point;
        }

        return points;
    }

    private static GameObject ObterOuCriarSpikePrefab(Material material)
    {
        GameObject existing = AssetDatabase.LoadAssetAtPath<GameObject>(SpikePrefabPath);
        if (existing != null)
            return existing;
        if (AssetDatabase.LoadMainAssetAtPath(SpikePrefabPath) != null)
            return null;

        GameObject marker = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        marker.name = "SpikeMarker";
        marker.transform.localScale = new Vector3(1.2f, 0.08f, 1.2f);
        RemoverColliders(marker);
        marker.GetComponent<Renderer>().sharedMaterial = material;

        GameObject spikes = new GameObject("Spikes");
        spikes.transform.SetParent(marker.transform, false);
        spikes.SetActive(false);
        Vector3[] spikePositions =
        {
            new Vector3(-0.3f, 0.45f, 0f),
            new Vector3(0f, 0.45f, 0f),
            new Vector3(0.3f, 0.45f, 0f)
        };

        foreach (Vector3 position in spikePositions)
        {
            GameObject spike = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            spike.name = "Spike";
            spike.transform.SetParent(spikes.transform, false);
            spike.transform.localPosition = position;
            spike.transform.localScale = new Vector3(0.18f, 0.55f, 0.18f);
            RemoverColliders(spike);
            spike.GetComponent<Renderer>().sharedMaterial = material;
        }

        SpikeMarker spikeMarker = marker.AddComponent<SpikeMarker>();
        spikeMarker.spikeVisual = spikes;
        spikeMarker.warningDuration = 1f;
        spikeMarker.damageRange = 1.2f;
        spikeMarker.damage = 15;
        spikeMarker.activeDuration = 0.6f;

        GameObject prefab = SalvarPrefabTemporario(marker, SpikePrefabPath);
        return prefab;
    }

    private static GameObject ObterOuCriarCorePrefab(Material material)
    {
        GameObject existing = AssetDatabase.LoadAssetAtPath<GameObject>(CorePrefabPath);
        if (existing != null)
            return existing;
        if (AssetDatabase.LoadMainAssetAtPath(CorePrefabPath) != null)
            return null;

        GameObject core = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        core.name = "Nucleo";
        core.transform.localScale = Vector3.one * 0.5f;
        core.GetComponent<Renderer>().sharedMaterial = material;
        return SalvarPrefabTemporario(core, CorePrefabPath);
    }

    private static GameObject ObterOuCriarSentinela(GameObject sentinelSource)
    {
        GameObject existing = AssetDatabase.LoadAssetAtPath<GameObject>(SentinelPrefabPath);
        if (existing != null)
            return existing;
        if (AssetDatabase.LoadMainAssetAtPath(SentinelPrefabPath) != null ||
            sentinelSource == null)
            return null;

        bool success;
        GameObject prefab = PrefabUtility.SaveAsPrefabAsset(
            sentinelSource,
            SentinelPrefabPath,
            out success);
        if (!success || prefab == null)
        {
            Debug.LogError("Não foi possível salvar o prefab Sentinela.", sentinelSource);
            return null;
        }

        AssetDatabase.SaveAssets();
        return AssetDatabase.LoadAssetAtPath<GameObject>(SentinelPrefabPath);
    }

    private static GameObject SalvarPrefabTemporario(GameObject temporaryObject, string assetPath)
    {
        bool success;
        GameObject savedPrefab = null;
        try
        {
            savedPrefab = PrefabUtility.SaveAsPrefabAsset(
                temporaryObject,
                assetPath,
                out success);
        }
        finally
        {
            UnityEngine.Object.DestroyImmediate(temporaryObject);
        }

        if (!success || savedPrefab == null)
        {
            Debug.LogError($"Não foi possível salvar o prefab em {assetPath}.");
            return null;
        }

        AssetDatabase.SaveAssets();
        return AssetDatabase.LoadAssetAtPath<GameObject>(assetPath);
    }

    private static Material ObterOuCriarMaterial(
        string assetPath,
        string materialName,
        Shader shader,
        Color color,
        bool emissive)
    {
        Material material = AssetDatabase.LoadAssetAtPath<Material>(assetPath);
        if (material == null)
        {
            if (AssetDatabase.LoadMainAssetAtPath(assetPath) != null)
                return null;

            material = new Material(shader);
            material.name = materialName;
            AssetDatabase.CreateAsset(material, assetPath);
        }
        else
        {
            Undo.RecordObject(material, "Atualizar " + materialName);
            material.shader = shader;
        }

        if (material.HasProperty("_BaseColor"))
            material.SetColor("_BaseColor", color);
        if (material.HasProperty("_Color"))
            material.SetColor("_Color", color);

        if (emissive)
        {
            material.EnableKeyword("_EMISSION");
            if (material.HasProperty("_EmissionColor"))
                material.SetColor("_EmissionColor", color * 3f);
        }

        EditorUtility.SetDirty(material);
        return material;
    }

    private static AnimatorController ObterOuCriarAnimatorController(string modelPath)
    {
        AnimatorController controller =
            AssetDatabase.LoadAssetAtPath<AnimatorController>(BossControllerPath);

        if (controller == null)
        {
            if (AssetDatabase.LoadMainAssetAtPath(BossControllerPath) != null)
                return null;

            controller = AnimatorController.CreateAnimatorControllerAtPath(BossControllerPath);
        }

        if (controller == null)
            return null;

        AnimatorControllerLayer[] layers = controller.layers;
        if (layers.Length == 0 || layers[0].stateMachine == null)
            return null;

        AnimatorStateMachine stateMachine = layers[0].stateMachine;
        Undo.RecordObject(controller, "Configurar Boss.controller");
        Undo.RecordObject(stateMachine, "Configurar estados de Boss.controller");

        AnimatorState defaultState = stateMachine.defaultState;
        if (defaultState == null)
        {
            defaultState = EncontrarEstado(stateMachine, "Idle");
            if (defaultState == null)
                defaultState = stateMachine.AddState("Idle", new Vector3(0f, 0f, 0f));
            stateMachine.defaultState = defaultState;
        }
        else if (defaultState.name == "New State")
        {
            defaultState.name = "Idle";
        }

        AnimationClip idleClip = EncontrarClip(modelPath, "Idle");
        if (idleClip != null)
            defaultState.motion = idleClip;

        foreach (string trigger in BossTriggers)
            GarantirParametroTrigger(controller, trigger);

        for (int i = 0; i < BossTriggers.Length; i++)
        {
            string trigger = BossTriggers[i];
            AnimatorState state = EncontrarEstado(stateMachine, trigger);
            if (state == null)
                state = stateMachine.AddState(trigger, new Vector3(280f, i * 70f, 0f));

            AnimationClip clip = EncontrarClip(modelPath, trigger);
            state.motion = clip;
            if (clip == null)
            {
                Debug.LogWarning(
                    $"Boss.controller: nenhum clipe com '{trigger}' foi encontrado em {modelPath}. O estado ficará vazio.",
                    controller);
            }
            else
            {
                GarantirTransicaoDeRetorno(state, defaultState);
            }

            GarantirTransicaoAnyState(stateMachine, state, trigger);
            EditorUtility.SetDirty(state);
        }

        EditorUtility.SetDirty(defaultState);
        EditorUtility.SetDirty(stateMachine);
        EditorUtility.SetDirty(controller);
        AssetDatabase.SaveAssets();
        return controller;
    }

    private static void GarantirParametroTrigger(AnimatorController controller, string trigger)
    {
        AnimatorControllerParameter[] parameters = controller.parameters;
        for (int i = 0; i < parameters.Length; i++)
        {
            AnimatorControllerParameter parameter = parameters[i];
            if (parameter.name != trigger)
                continue;

            if (parameter.type == AnimatorControllerParameterType.Trigger)
                return;

            controller.RemoveParameter(i);
            break;
        }

        controller.AddParameter(trigger, AnimatorControllerParameterType.Trigger);
    }

    private static void GarantirTransicaoAnyState(
        AnimatorStateMachine stateMachine,
        AnimatorState destination,
        string trigger)
    {
        AnimatorStateTransition transition = null;
        foreach (AnimatorStateTransition candidate in stateMachine.anyStateTransitions)
        {
            if (candidate.destinationState == destination)
            {
                transition = candidate;
                break;
            }
        }

        if (transition == null)
            transition = stateMachine.AddAnyStateTransition(destination);

        transition.hasExitTime = false;
        transition.duration = 0.05f;
        transition.canTransitionToSelf = false;

        bool hasTriggerCondition = false;
        foreach (AnimatorCondition condition in transition.conditions)
        {
            if (condition.parameter == trigger &&
                condition.mode == AnimatorConditionMode.If)
            {
                hasTriggerCondition = true;
                break;
            }
        }

        if (!hasTriggerCondition)
            transition.AddCondition(AnimatorConditionMode.If, 0f, trigger);
        EditorUtility.SetDirty(transition);
    }

    private static void GarantirTransicaoDeRetorno(
        AnimatorState state,
        AnimatorState defaultState)
    {
        if (state == defaultState)
            return;

        AnimatorStateTransition transition = null;
        foreach (AnimatorStateTransition candidate in state.transitions)
        {
            if (candidate.destinationState == defaultState)
            {
                transition = candidate;
                break;
            }
        }

        if (transition == null)
            transition = state.AddTransition(defaultState);

        transition.hasExitTime = true;
        transition.exitTime = 1f;
        transition.duration = 0.05f;
        EditorUtility.SetDirty(transition);
    }

    private static AnimatorState EncontrarEstado(
        AnimatorStateMachine stateMachine,
        string stateName)
    {
        foreach (ChildAnimatorState childState in stateMachine.states)
        {
            if (childState.state.name == stateName)
                return childState.state;
        }

        return null;
    }

    private static AnimationClip EncontrarClip(string modelPath, string trigger)
    {
        if (string.IsNullOrEmpty(modelPath))
            return null;

        UnityEngine.Object[] assets = AssetDatabase.LoadAllAssetsAtPath(modelPath);
        foreach (UnityEngine.Object asset in assets)
        {
            AnimationClip clip = asset as AnimationClip;
            if (clip != null &&
                clip.name.IndexOf(trigger, StringComparison.OrdinalIgnoreCase) >= 0)
                return clip;
        }

        return null;
    }

    private static string EncontrarModeloBoss(GameObject boss, Animator animator)
    {
        string path = PrefabUtility.GetPrefabAssetPathOfNearestInstanceRoot(boss);
        if (AssetDatabase.LoadMainAssetAtPath(path) is GameObject &&
            EhModelo(path))
            return path;

        if (animator != null)
        {
            UnityEngine.Object source =
                PrefabUtility.GetCorrespondingObjectFromSource(animator.gameObject);
            path = AssetDatabase.GetAssetPath(source);
            if (EhModelo(path))
                return path;
        }

        string fallback = "Assets/_Project/Art/Characters/Imperador_Rubro.glb";
        if (AssetDatabase.LoadMainAssetAtPath(fallback) != null)
            return fallback;

        string[] modelGuids = AssetDatabase.FindAssets(
            "t:Model",
            new[] { "Assets/_Project/Art/Characters" });
        foreach (string guid in modelGuids)
        {
            path = AssetDatabase.GUIDToAssetPath(guid);
            if (Path.GetFileNameWithoutExtension(path).IndexOf(
                    "Imperador",
                    StringComparison.OrdinalIgnoreCase) >= 0)
                return path;
        }

        return null;
    }

    private static bool EhModelo(string assetPath)
    {
        string extension = Path.GetExtension(assetPath);
        return extension.Equals(".fbx", StringComparison.OrdinalIgnoreCase) ||
               extension.Equals(".glb", StringComparison.OrdinalIgnoreCase) ||
               extension.Equals(".gltf", StringComparison.OrdinalIgnoreCase);
    }

    private static NavMeshSurface PrepararNavMesh(Scene scene)
    {
        GameObject navMeshObject = EncontrarNaCena(scene, "NavMesh");
        if (navMeshObject == null)
        {
            navMeshObject = new GameObject("NavMesh");
            Undo.RegisterCreatedObjectUndo(navMeshObject, "Criar NavMesh");
        }

        NavMeshSurface surface = navMeshObject.GetComponent<NavMeshSurface>();
        if (surface == null)
            surface = Undo.AddComponent<NavMeshSurface>(navMeshObject);

        Undo.RecordObject(surface, "Configurar NavMesh Surface");
        surface.enabled = true;
        surface.collectObjects = CollectObjects.All;
        EditorUtility.SetDirty(surface);
        PrefabUtility.RecordPrefabInstancePropertyModifications(surface);
        return surface;
    }

    private static GameObject EncontrarNaCenaPorTag(Scene scene, string tag)
    {
        foreach (GameObject root in scene.GetRootGameObjects())
        {
            foreach (Transform item in root.GetComponentsInChildren<Transform>(true))
            {
                if (item.gameObject.tag == tag && item.gameObject.activeInHierarchy)
                    return item.gameObject;
            }
        }

        return null;
    }

    private static GameObject EncontrarNaCena(Scene scene, string objectName)
    {
        foreach (GameObject root in scene.GetRootGameObjects())
        {
            foreach (Transform item in root.GetComponentsInChildren<Transform>(true))
            {
                if (item.name == objectName)
                    return item.gameObject;
            }
        }

        return null;
    }

    private static void RemoverColliders(GameObject target)
    {
        foreach (Collider collider in target.GetComponents<Collider>())
            UnityEngine.Object.DestroyImmediate(collider);
    }

    private static bool CriarPastasNecessarias()
    {
        return GarantirPasta("Assets/_Project", "Prefabs") &&
               GarantirPasta("Assets/_Project", "Materials") &&
               GarantirPasta("Assets/_Project", "Animations");
    }

    private static bool GarantirPasta(string parent, string folderName)
    {
        string path = parent + "/" + folderName;
        if (AssetDatabase.IsValidFolder(path))
            return true;

        return AssetDatabase.CreateFolder(parent, folderName) != string.Empty;
    }

    private static void MostrarErro(string message)
    {
        EditorUtility.DisplayDialog("Montar Boss", message, "OK");
    }
}

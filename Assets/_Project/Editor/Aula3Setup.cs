using System;
using Unity.AI.Navigation;
using Unity.AI.Navigation.Editor;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.SceneManagement;

public static class Aula3Setup
{
    private static readonly Vector3[] RouteAPositions =
    {
        new Vector3(-21f, 0.05f, -11f),
        new Vector3(-12f, 0.05f, -11f),
        new Vector3(-12f, 0.05f, 11f),
        new Vector3(-21f, 0.05f, 11f)
    };

    private static readonly Vector3[] RouteBPositions =
    {
        new Vector3(-4f, 0.05f, -3.5f),
        new Vector3(4f, 0.05f, 0f),
        new Vector3(-4f, 0.05f, 3.5f)
    };

    [MenuItem("bip_project/Aula 3/Gerar NavMesh")]
    private static void GerarNavMesh()
    {
        if (EditorApplication.isPlayingOrWillChangePlaymode)
        {
            EditorUtility.DisplayDialog(
                "Gerar NavMesh",
                "Saia do Play Mode antes de gerar o NavMesh.",
                "OK");
            return;
        }

        Scene scene = SceneManager.GetActiveScene();
        if (!scene.IsValid() || !scene.isLoaded)
        {
            EditorUtility.DisplayDialog(
                "Gerar NavMesh",
                "Abra uma cena antes de gerar o NavMesh.",
                "OK");
            return;
        }

        Undo.IncrementCurrentGroup();
        int undoGroup = Undo.GetCurrentGroup();
        Undo.SetCurrentGroupName("Gerar NavMesh da Aula 3");

        GameObject navMeshObject = EncontrarNavMesh(scene);
        if (navMeshObject == null)
        {
            navMeshObject = new GameObject("NavMesh");
            Undo.RegisterCreatedObjectUndo(navMeshObject, "Criar NavMesh");
        }

        if (!navMeshObject.activeSelf)
        {
            Undo.RecordObject(navMeshObject, "Ativar NavMesh");
            navMeshObject.SetActive(true);
        }

        NavMeshSurface surface = navMeshObject.GetComponent<NavMeshSurface>();
        if (surface == null)
            surface = Undo.AddComponent<NavMeshSurface>(navMeshObject);

        Undo.RecordObject(surface, "Configurar NavMesh Surface");
        surface.enabled = true;
        surface.collectObjects = CollectObjects.All;

        int configuredBoxes = ConfigurarCaixas(scene);
        EditorUtility.SetDirty(surface);
        EditorSceneManager.MarkSceneDirty(scene);
        Selection.activeGameObject = navMeshObject;
        Undo.CollapseUndoOperations(undoGroup);

        NavMeshAssetManager.instance.StartBakingSurfaces(
            new UnityEngine.Object[] { surface });

        Debug.Log(
            $"Bake do NavMesh iniciado. {configuredBoxes} objetos Caixa_ configurados com NavMeshObstacle e Carve. Aguarde a conclusão antes de salvar a cena.",
            surface);
    }

    [MenuItem("bip_project/Aula 3/Criar Rotas e Sentinelas")]
    private static void CriarRotasESentinelas()
    {
        if (EditorApplication.isPlayingOrWillChangePlaymode)
        {
            EditorUtility.DisplayDialog(
                "Criar Rotas e Sentinelas",
                "Saia do Play Mode antes de configurar as rotas.",
                "OK");
            return;
        }

        Scene scene = SceneManager.GetActiveScene();
        if (!scene.IsValid() || !scene.isLoaded)
        {
            EditorUtility.DisplayDialog(
                "Criar Rotas e Sentinelas",
                "Abra uma cena antes de configurar as rotas.",
                "OK");
            return;
        }

        GameObject[] selected = Selection.gameObjects;
        GameObject sentinelA = Selection.activeGameObject;
        if (selected.Length != 2 || sentinelA == null ||
            (selected[0] != sentinelA && selected[1] != sentinelA))
        {
            EditorUtility.DisplayDialog(
                "Criar Rotas e Sentinelas",
                "Selecione exatamente dois objetos e deixe o que deve ser Sentinela_A como objeto ativo da seleção.",
                "OK");
            return;
        }

        GameObject sentinelB = selected[0] == sentinelA ? selected[1] : selected[0];
        if (sentinelA.scene != scene || sentinelB.scene != scene)
        {
            EditorUtility.DisplayDialog(
                "Criar Rotas e Sentinelas",
                "Os dois objetos selecionados precisam pertencer à cena ativa.",
                "OK");
            return;
        }

        Transform patio = EncontrarNaCena(scene, "Zona2_Patio");
        if (patio == null)
        {
            EditorUtility.DisplayDialog(
                "Criar Rotas e Sentinelas",
                "Não encontrei Zona2_Patio na cena ativa.",
                "OK");
            return;
        }

        if (!EditorUtility.DisplayDialog(
                "Criar Rotas e Sentinelas",
                $"{sentinelA.name} será Sentinela_A e seguirá Route_A. " +
                $"{sentinelB.name} será Sentinela_B e seguirá Route_B. Continuar?",
                "Continuar",
                "Cancelar"))
            return;

        if (!GarantirTagELayerEnemy(out int enemyLayer))
            return;

        Undo.IncrementCurrentGroup();
        int undoGroup = Undo.GetCurrentGroup();
        Undo.SetCurrentGroupName("Criar Rotas e Sentinelas");

        Transform firstWaypointA = CriarRota(
            patio,
            "Route_A",
            new[] { "WP_A1", "WP_A2", "WP_A3", "WP_A4" },
            RouteAPositions);
        Transform firstWaypointB = CriarRota(
            patio,
            "Route_B",
            new[] { "WP_B1", "WP_B2", "WP_B3" },
            RouteBPositions);

        ConfigurarSentinela(sentinelA, "Sentinela_A", firstWaypointA.position, enemyLayer);
        ConfigurarSentinela(sentinelB, "Sentinela_B", firstWaypointB.position, enemyLayer);

        EditorSceneManager.MarkSceneDirty(scene);
        Undo.CollapseUndoOperations(undoGroup);

        Debug.Log(
            "Rotas criadas em Zona2_Patio. Sentinela_A inicia em WP_A1 e Sentinela_B em WP_B1.");
    }

    [MenuItem("bip_project/Aula 3/Ligar Sentinelas")]
    private static void LigarSentinelas()
    {
        if (EditorApplication.isPlayingOrWillChangePlaymode)
        {
            EditorUtility.DisplayDialog(
                "Ligar Sentinelas",
                "Saia do Play Mode antes de ligar os Sentinelas.",
                "OK");
            return;
        }

        Scene scene = SceneManager.GetActiveScene();
        if (!scene.IsValid() || !scene.isLoaded)
        {
            EditorUtility.DisplayDialog(
                "Ligar Sentinelas",
                "Abra uma cena antes de ligar os Sentinelas.",
                "OK");
            return;
        }

        Transform sentinelA = EncontrarNaCena(scene, "Sentinela_A");
        Transform sentinelB = EncontrarNaCena(scene, "Sentinela_B");
        Transform routeA = EncontrarNaCena(scene, "Route_A");
        Transform routeB = EncontrarNaCena(scene, "Route_B");
        Transform[] waypointsA = EncontrarWaypoints(routeA, "WP_A1", "WP_A2", "WP_A3", "WP_A4");
        Transform[] waypointsB = EncontrarWaypoints(routeB, "WP_B1", "WP_B2", "WP_B3");
        int defaultLayer = LayerMask.NameToLayer("Default");

        if (sentinelA == null || sentinelB == null ||
            waypointsA == null || waypointsB == null || defaultLayer < 0)
        {
            EditorUtility.DisplayDialog(
                "Ligar Sentinelas",
                "Não encontrei os dois Sentinelas, todos os waypoints das rotas ou a layer Default. " +
                "Crie primeiro as rotas e os Sentinelas.",
                "OK");
            return;
        }

        Undo.IncrementCurrentGroup();
        int undoGroup = Undo.GetCurrentGroup();
        Undo.SetCurrentGroupName("Ligar Sentinelas");

        ConfigurarGuardAI(sentinelA.gameObject, routeA, waypointsA, defaultLayer);
        ConfigurarGuardAI(sentinelB.gameObject, routeB, waypointsB, defaultLayer);

        EditorSceneManager.MarkSceneDirty(scene);
        Undo.CollapseUndoOperations(undoGroup);

        Debug.Log(
            "GuardAI ligado: Sentinela_A usa Route_A e Sentinela_B usa Route_B. obstacleMask = Default.");
    }

    [MenuItem("bip_project/Aula 3/Posicionar Sentinelas Atrás das Caixas")]
    private static void PosicionarSentinelasAtrasDasCaixas()
    {
        if (EditorApplication.isPlayingOrWillChangePlaymode)
        {
            EditorUtility.DisplayDialog(
                "Posicionar Sentinelas",
                "Saia do Play Mode antes de posicionar os Sentinelas.",
                "OK");
            return;
        }

        Scene scene = SceneManager.GetActiveScene();
        if (!scene.IsValid() || !scene.isLoaded)
        {
            EditorUtility.DisplayDialog(
                "Posicionar Sentinelas",
                "Abra uma cena antes de posicionar os Sentinelas.",
                "OK");
            return;
        }

        Transform sentinelA = EncontrarNaCena(scene, "Sentinela_A");
        Transform sentinelB = EncontrarNaCena(scene, "Sentinela_B");
        Transform box2 = EncontrarNaCena(scene, "Caixa_02");
        Transform box4 = EncontrarNaCena(scene, "Caixa_04");
        GameObject player = GameObject.FindGameObjectWithTag("Player");

        if (sentinelA == null || sentinelB == null || box2 == null || box4 == null ||
            player == null || player.scene != scene)
        {
            EditorUtility.DisplayDialog(
                "Posicionar Sentinelas",
                "Preciso encontrar Sentinela_A, Sentinela_B, Caixa_02, Caixa_04 e o Bip com tag Player na cena ativa.",
                "OK");
            return;
        }

        if (!TryCalcularPosicaoAtrasDaCaixa(box2, player.transform.position, out Vector3 positionA) ||
            !TryCalcularPosicaoAtrasDaCaixa(box4, player.transform.position, out Vector3 positionB))
        {
            EditorUtility.DisplayDialog(
                "Posicionar Sentinelas",
                "Não encontrei uma posição válida no NavMesh atrás de uma das caixas. Gere o NavMesh e tente novamente.",
                "OK");
            return;
        }

        Undo.IncrementCurrentGroup();
        int undoGroup = Undo.GetCurrentGroup();
        Undo.SetCurrentGroupName("Posicionar Sentinelas Atrás das Caixas");

        Undo.RecordObject(sentinelA, "Posicionar Sentinela_A");
        sentinelA.position = positionA;
        EditorUtility.SetDirty(sentinelA);

        Undo.RecordObject(sentinelB, "Posicionar Sentinela_B");
        sentinelB.position = positionB;
        EditorUtility.SetDirty(sentinelB);

        EditorSceneManager.MarkSceneDirty(scene);
        Undo.CollapseUndoOperations(undoGroup);

        Debug.Log(
            $"Sentinela_A posicionado atrás da Caixa_02 em {positionA}; " +
            $"Sentinela_B atrás da Caixa_04 em {positionB}.",
            sentinelA);
    }

    [MenuItem("bip_project/Aula 3/Gerar NavMesh", true)]
    private static bool PodeGerarNavMesh()
    {
        return !EditorApplication.isPlayingOrWillChangePlaymode;
    }

    [MenuItem("bip_project/Aula 3/Criar Rotas e Sentinelas", true)]
    private static bool PodeCriarRotasESentinelas()
    {
        return !EditorApplication.isPlayingOrWillChangePlaymode;
    }

    [MenuItem("bip_project/Aula 3/Ligar Sentinelas", true)]
    private static bool PodeLigarSentinelas()
    {
        return !EditorApplication.isPlayingOrWillChangePlaymode;
    }

    [MenuItem("bip_project/Aula 3/Posicionar Sentinelas Atrás das Caixas", true)]
    private static bool PodePosicionarSentinelasAtrasDasCaixas()
    {
        return !EditorApplication.isPlayingOrWillChangePlaymode;
    }

    private static bool TryCalcularPosicaoAtrasDaCaixa(
        Transform box,
        Vector3 playerPosition,
        out Vector3 position)
    {
        position = Vector3.zero;
        BoxCollider boxCollider = box.GetComponent<BoxCollider>();
        if (boxCollider == null)
            return false;

        Vector3 awayFromPlayer = box.position - playerPosition;
        awayFromPlayer.y = 0f;
        if (awayFromPlayer.sqrMagnitude <= 0.001f)
            return false;

        awayFromPlayer.Normalize();
        Bounds bounds = boxCollider.bounds;
        float projectedHalfExtent =
            Mathf.Abs(awayFromPlayer.x) * bounds.extents.x +
            Mathf.Abs(awayFromPlayer.z) * bounds.extents.z;
        const float gap = 1.25f;

        Vector3 requestedPosition = box.position +
                                    awayFromPlayer * (projectedHalfExtent + gap);
        requestedPosition.y = bounds.min.y + 0.1f;

        if (!NavMesh.SamplePosition(
                requestedPosition,
                out NavMeshHit hit,
                2f,
                NavMesh.AllAreas))
            return false;

        position = hit.position;
        return true;
    }

    private static Transform EncontrarNaCena(Scene scene, string objectName)
    {
        foreach (GameObject root in scene.GetRootGameObjects())
        {
            foreach (Transform item in root.GetComponentsInChildren<Transform>(true))
            {
                if (item.name == objectName)
                    return item;
            }
        }

        return null;
    }

    private static Transform[] EncontrarWaypoints(Transform route, params string[] waypointNames)
    {
        if (route == null)
            return null;

        Transform[] result = new Transform[waypointNames.Length];
        for (int i = 0; i < waypointNames.Length; i++)
        {
            result[i] = route.Find(waypointNames[i]);
            if (result[i] == null)
                return null;
        }

        return result;
    }

    private static void ConfigurarGuardAI(
        GameObject sentinel,
        Transform route,
        Transform[] waypoints,
        int defaultLayer)
    {
        GuardAI guardAI = sentinel.GetComponent<GuardAI>();
        if (guardAI == null)
            guardAI = Undo.AddComponent<GuardAI>(sentinel);
        Undo.RecordObject(guardAI, "Configurar GuardAI");

        NavMeshAgent agent = sentinel.GetComponent<NavMeshAgent>();
        if (agent == null)
            agent = Undo.AddComponent<NavMeshAgent>(sentinel);
        else
            Undo.RecordObject(agent, "Ativar NavMeshAgent");
        agent.enabled = true;

        guardAI.agent = agent;
        guardAI.animator = sentinel.GetComponentInChildren<Animator>(true);
        GameObject player = GameObject.FindGameObjectWithTag("Player");
        guardAI.player = player != null ? player.transform : null;
        guardAI.patrolRoute = route;
        guardAI.waypoints = waypoints;
        guardAI.obstacleMask = 1 << defaultLayer;
        guardAI.enabled = true;

        EditorUtility.SetDirty(agent);
        EditorUtility.SetDirty(guardAI);
    }

    private static Transform CriarRota(
        Transform patio,
        string routeName,
        string[] waypointNames,
        Vector3[] waypointPositions)
    {
        Transform route = patio.Find(routeName);
        if (route == null)
        {
            GameObject routeObject = new GameObject(routeName);
            Undo.RegisterCreatedObjectUndo(routeObject, "Criar " + routeName);
            Undo.SetTransformParent(routeObject.transform, patio, "Organizar " + routeName);
            route = routeObject.transform;
        }

        Undo.RecordObject(route, "Configurar " + routeName);
        route.localPosition = Vector3.zero;
        route.localRotation = Quaternion.identity;
        route.localScale = Vector3.one;

        for (int i = 0; i < waypointNames.Length; i++)
        {
            Transform waypoint = route.Find(waypointNames[i]);
            if (waypoint == null)
            {
                GameObject waypointObject = new GameObject(waypointNames[i]);
                Undo.RegisterCreatedObjectUndo(waypointObject, "Criar " + waypointNames[i]);
                Undo.SetTransformParent(waypointObject.transform, route, "Organizar " + waypointNames[i]);
                waypoint = waypointObject.transform;
            }

            Undo.RecordObject(waypoint, "Posicionar " + waypointNames[i]);
            waypoint.localPosition = waypointPositions[i];
            waypoint.localRotation = Quaternion.identity;
            waypoint.localScale = Vector3.one;
            EditorUtility.SetDirty(waypoint.gameObject);
        }

        EditorUtility.SetDirty(route.gameObject);
        return route.Find(waypointNames[0]);
    }

    private static void ConfigurarSentinela(
        GameObject sentinel,
        string sentinelName,
        Vector3 startPosition,
        int enemyLayer)
    {
        Undo.RecordObject(sentinel, "Configurar " + sentinelName);
        sentinel.name = sentinelName;
        sentinel.tag = "Enemy";

        foreach (Transform child in sentinel.GetComponentsInChildren<Transform>(true))
        {
            if (child.gameObject.layer == enemyLayer)
                continue;

            Undo.RecordObject(child.gameObject, "Definir layer Enemy");
            child.gameObject.layer = enemyLayer;
            EditorUtility.SetDirty(child.gameObject);
        }

        Undo.RecordObject(sentinel.transform, "Posicionar " + sentinelName);
        sentinel.transform.position = startPosition;

        NavMeshAgent agent = sentinel.GetComponent<NavMeshAgent>();
        if (agent == null)
            agent = Undo.AddComponent<NavMeshAgent>(sentinel);
        else
            Undo.RecordObject(agent, "Configurar NavMeshAgent");
        agent.enabled = true;

        Health health = sentinel.GetComponent<Health>();
        if (health == null)
            health = Undo.AddComponent<Health>(sentinel);
        else
            Undo.RecordObject(health, "Configurar vida " + sentinelName);
        health.maxHealth = 60;
        health.invulnerable = false;

        if (sentinel.GetComponent<DisableOnDeath>() == null)
            Undo.AddComponent<DisableOnDeath>(sentinel);

        EditorUtility.SetDirty(sentinel);
        EditorUtility.SetDirty(agent);
        EditorUtility.SetDirty(health);
    }

    private static bool GarantirTagELayerEnemy(out int enemyLayer)
    {
        enemyLayer = LayerMask.NameToLayer("Enemy");
        UnityEngine.Object[] tagManagers =
            AssetDatabase.LoadAllAssetsAtPath("ProjectSettings/TagManager.asset");
        if (tagManagers.Length == 0)
        {
            EditorUtility.DisplayDialog(
                "Criar Rotas e Sentinelas",
                "Não foi possível carregar ProjectSettings/TagManager.asset.",
                "OK");
            return false;
        }

        SerializedObject tagManager = new SerializedObject(tagManagers[0]);
        tagManager.Update();
        SerializedProperty tags = tagManager.FindProperty("tags");
        SerializedProperty layers = tagManager.FindProperty("layers");
        if (tags == null || layers == null)
        {
            EditorUtility.DisplayDialog(
                "Criar Rotas e Sentinelas",
                "Não foi possível localizar as tags ou layers do projeto.",
                "OK");
            return false;
        }

        bool hasEnemyTag = false;
        for (int i = 0; i < tags.arraySize; i++)
        {
            if (tags.GetArrayElementAtIndex(i).stringValue == "Enemy")
            {
                hasEnemyTag = true;
                break;
            }
        }

        for (int i = 0; i < layers.arraySize; i++)
        {
            if (layers.GetArrayElementAtIndex(i).stringValue == "Enemy")
            {
                enemyLayer = i;
                break;
            }
        }

        bool hasEnemyLayer = enemyLayer >= 0;
        if (!hasEnemyLayer)
        {
            for (int i = 8; i < layers.arraySize; i++)
            {
                if (!string.IsNullOrEmpty(layers.GetArrayElementAtIndex(i).stringValue))
                    continue;

                enemyLayer = i;
                break;
            }

            if (enemyLayer < 0)
            {
                EditorUtility.DisplayDialog(
                    "Criar Rotas e Sentinelas",
                    "Não há um slot livre para criar a layer Enemy.",
                    "OK");
                return false;
            }
        }

        if (!hasEnemyTag || !hasEnemyLayer)
        {
            Undo.RecordObject(tagManagers[0], "Criar tag/layer Enemy");
            if (!hasEnemyTag)
            {
                int tagIndex = tags.arraySize;
                tags.InsertArrayElementAtIndex(tagIndex);
                tags.GetArrayElementAtIndex(tagIndex).stringValue = "Enemy";
            }

            if (!hasEnemyLayer)
                layers.GetArrayElementAtIndex(enemyLayer).stringValue = "Enemy";

            tagManager.ApplyModifiedProperties();
            EditorUtility.SetDirty(tagManagers[0]);
            AssetDatabase.SaveAssets();
        }

        return true;
    }

    private static GameObject EncontrarNavMesh(Scene scene)
    {
        foreach (GameObject root in scene.GetRootGameObjects())
        {
            foreach (Transform item in root.GetComponentsInChildren<Transform>(true))
            {
                if (item.name == "NavMesh")
                    return item.gameObject;
            }
        }

        return null;
    }

    private static int ConfigurarCaixas(Scene scene)
    {
        int configuredBoxes = 0;
        foreach (GameObject root in scene.GetRootGameObjects())
        {
            foreach (Transform item in root.GetComponentsInChildren<Transform>(true))
            {
                if (!item.name.StartsWith("Caixa_", StringComparison.Ordinal))
                    continue;

                NavMeshObstacle obstacle = item.GetComponent<NavMeshObstacle>();
                if (obstacle == null)
                    obstacle = Undo.AddComponent<NavMeshObstacle>(item.gameObject);
                else
                    Undo.RecordObject(obstacle, "Configurar obstáculo da caixa");

                obstacle.enabled = true;
                obstacle.shape = NavMeshObstacleShape.Box;
                obstacle.carving = true;

                BoxCollider boxCollider = item.GetComponent<BoxCollider>();
                if (boxCollider != null)
                {
                    obstacle.center = boxCollider.center;
                    obstacle.size = boxCollider.size;
                }

                EditorUtility.SetDirty(obstacle);
                configuredBoxes++;
            }
        }

        return configuredBoxes;
    }
}

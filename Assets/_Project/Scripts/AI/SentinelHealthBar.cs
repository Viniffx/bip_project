using UnityEngine;
using UnityEngine.UI;

[DisallowMultipleComponent]
public class SentinelHealthBar : MonoBehaviour
{
    [Header("Visibilidade")]
    public float showDistance = 10f;
    public float hideDistance = 11.5f;

    [Header("Aparencia")]
    public float heightOffset = 0.25f;

    private Health health;
    private GuardAI guardAI;
    private Transform player;
    private Camera mainCamera;
    private Canvas worldCanvas;

    private void Start()
    {
        health = GetComponent<Health>();
        if (health == null)
        {
            Debug.LogError($"{name}: SentinelHealthBar precisa de Health no mesmo objeto.", this);
            enabled = false;
            return;
        }

        guardAI = GetComponent<GuardAI>();
        mainCamera = Camera.main;
        AtualizarReferenciaPlayer();
        CriarBarra();
    }

    private void Update()
    {
        if (worldCanvas == null)
            return;

        AtualizarReferenciaPlayer();
        if (player == null)
            return;

        bool isVisible = worldCanvas.gameObject.activeSelf;
        float distanceLimit = isVisible ? hideDistance : showDistance;
        Vector3 offset = player.position - transform.position;
        bool shouldBeVisible = player.gameObject.activeInHierarchy &&
                               offset.sqrMagnitude <= distanceLimit * distanceLimit;

        if (isVisible != shouldBeVisible)
            worldCanvas.gameObject.SetActive(shouldBeVisible);
    }

    private void LateUpdate()
    {
        if (worldCanvas == null || !worldCanvas.gameObject.activeInHierarchy)
            return;

        if (mainCamera == null || !mainCamera.isActiveAndEnabled)
            mainCamera = Camera.main;

        if (mainCamera == null)
            return;

        Vector3 direction = mainCamera.transform.position - worldCanvas.transform.position;
        direction.y = 0f;
        if (direction.sqrMagnitude > 0.0001f)
            worldCanvas.transform.rotation = Quaternion.LookRotation(direction);
    }

    private void CriarBarra()
    {
        GameObject canvasObject = new GameObject(
            "Barra de Vida do Sentinela",
            typeof(RectTransform),
            typeof(Canvas));
        canvasObject.transform.SetParent(transform, false);
        canvasObject.SetActive(false);

        Canvas canvas = canvasObject.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.WorldSpace;
        canvas.overrideSorting = true;
        canvas.sortingOrder = 20;

        RectTransform canvasRect = canvasObject.GetComponent<RectTransform>();
        canvasRect.sizeDelta = new Vector2(120f, 16f);
        float parentScale = Mathf.Max(
            Mathf.Abs(transform.lossyScale.x),
            Mathf.Abs(transform.lossyScale.y),
            Mathf.Abs(transform.lossyScale.z),
            0.01f);
        canvasRect.localScale = Vector3.one * (0.01f / parentScale);

        GameObject barObject = new GameObject(
            "Barra",
            typeof(RectTransform),
            typeof(CanvasRenderer),
            typeof(Image),
            typeof(Slider));
        barObject.transform.SetParent(canvasRect, false);
        barObject.SetActive(false);

        RectTransform barRect = barObject.GetComponent<RectTransform>();
        barRect.anchorMin = Vector2.zero;
        barRect.anchorMax = Vector2.one;
        barRect.offsetMin = Vector2.zero;
        barRect.offsetMax = Vector2.zero;

        Image background = barObject.GetComponent<Image>();
        background.color = new Color(0.08f, 0.08f, 0.08f, 0.9f);
        background.raycastTarget = false;

        GameObject fillObject = new GameObject(
            "Preenchimento",
            typeof(RectTransform),
            typeof(CanvasRenderer),
            typeof(Image));
        fillObject.transform.SetParent(barRect, false);

        RectTransform fillRect = fillObject.GetComponent<RectTransform>();
        fillRect.anchorMin = Vector2.zero;
        fillRect.anchorMax = Vector2.one;
        fillRect.offsetMin = new Vector2(2f, 2f);
        fillRect.offsetMax = new Vector2(-2f, -2f);

        Image fill = fillObject.GetComponent<Image>();
        fill.color = new Color(0.82f, 0.08f, 0.08f, 1f);
        fill.raycastTarget = false;

        Slider slider = barObject.GetComponent<Slider>();
        slider.minValue = 0f;
        slider.maxValue = 1f;
        slider.value = 1f;
        slider.fillRect = fillRect;
        slider.targetGraphic = background;
        slider.direction = Slider.Direction.LeftToRight;
        slider.transition = Selectable.Transition.None;
        slider.interactable = false;

        HealthBar healthBar = barObject.AddComponent<HealthBar>();
        healthBar.health = health;
        healthBar.slider = slider;
        barObject.SetActive(true);

        worldCanvas = canvas;
        PosicionarAcimaDaCabeca(canvasRect);
    }

    private void PosicionarAcimaDaCabeca(RectTransform canvasRect)
    {
        float top = transform.position.y + 1.8f;
        Renderer[] renderers = GetComponentsInChildren<Renderer>(true);
        if (renderers.Length > 0)
        {
            Bounds bounds = renderers[0].bounds;
            for (int i = 1; i < renderers.Length; i++)
                bounds.Encapsulate(renderers[i].bounds);
            top = bounds.max.y;
        }

        canvasRect.position = new Vector3(
            transform.position.x,
            top + heightOffset,
            transform.position.z);
    }

    private void AtualizarReferenciaPlayer()
    {
        if (player != null && player.gameObject.activeInHierarchy)
            return;

        if (guardAI != null && guardAI.player != null &&
            guardAI.player.gameObject.activeInHierarchy)
        {
            player = guardAI.player;
            return;
        }

        GameObject playerObject = GameObject.FindGameObjectWithTag("Player");
        player = playerObject != null ? playerObject.transform : null;
    }

    private void OnValidate()
    {
        showDistance = Mathf.Max(0f, showDistance);
        hideDistance = Mathf.Max(showDistance, hideDistance);
        heightOffset = Mathf.Max(0f, heightOffset);
    }
}

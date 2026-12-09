using TMPro;
using UnityEngine;
using UnityEngine.UI;

[DisallowMultipleComponent]
public class BossHealthBar : MonoBehaviour
{
    private const float BarBottomOffset = 32f;
    private const float BarHeight = 30f;
    private const float BossNameOffset = 68f;
    private const float BossNameHeight = 26f;

    private BossController boss;
    private Health health;
    private GameObject hudRoot;
    private Slider slider;
    private TMP_Text healthText;
    private bool initialized;

    private void Start()
    {
        boss = GetComponent<BossController>();
        health = boss != null && boss.health != null
            ? boss.health
            : GetComponent<Health>();

        if (boss == null || health == null)
        {
            Debug.LogError($"{name}: BossHealthBar precisa de BossController e Health.", this);
            enabled = false;
            return;
        }

        CriarHud();
        initialized = true;
        InscreverEventos();
        AtualizarVida(health.Current, health.maxHealth);
        hudRoot.SetActive(false);
    }

    private void Update()
    {
        if (!initialized || hudRoot == null)
            return;

        bool shouldShow = boss.wakeUp && health.Current > 0;
        if (hudRoot.activeSelf != shouldShow)
            hudRoot.SetActive(shouldShow);
    }

    private void OnEnable()
    {
        if (initialized)
            InscreverEventos();
    }

    private void OnDisable()
    {
        if (!initialized)
            return;

        health.OnChanged.RemoveListener(AtualizarVida);
        if (hudRoot != null)
            hudRoot.SetActive(false);
    }

    private void OnDestroy()
    {
        if (health != null)
            health.OnChanged.RemoveListener(AtualizarVida);

        if (hudRoot != null)
            Destroy(hudRoot);
    }

    private void InscreverEventos()
    {
        if (health != null)
        {
            health.OnChanged.RemoveListener(AtualizarVida);
            health.OnChanged.AddListener(AtualizarVida);
        }
    }

    private void AtualizarVida(int current, int maximum)
    {
        if (slider != null)
            slider.value = maximum > 0 ? (float)current / maximum : 0f;

        if (healthText != null)
            healthText.text = $"{current} / {maximum}";
    }

    private void CriarHud()
    {
        hudRoot = new GameObject(
            "Boss Health HUD",
            typeof(RectTransform),
            typeof(Canvas),
            typeof(CanvasScaler));

        Canvas canvas = hudRoot.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 100;

        CanvasScaler scaler = hudRoot.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920f, 1080f);
        scaler.matchWidthOrHeight = 0.5f;

        CriarBarra(canvas.transform);
        CriarTextoVida(canvas.transform);
        CriarNomeBoss(canvas.transform);
    }

    private void CriarBarra(Transform parent)
    {
        GameObject barObject = new GameObject(
            "Boss Health Bar",
            typeof(RectTransform),
            typeof(CanvasRenderer),
            typeof(Image),
            typeof(Slider));
        barObject.transform.SetParent(parent, false);

        RectTransform barRect = barObject.GetComponent<RectTransform>();
        ConfigurarLarguraCentral(barRect, BarHeight, BarBottomOffset, 0.5f);

        Image background = barObject.GetComponent<Image>();
        background.color = new Color(0.035f, 0.035f, 0.045f, 0.92f);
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
        fillRect.offsetMin = new Vector2(3f, 3f);
        fillRect.offsetMax = new Vector2(-3f, -3f);

        Image fill = fillObject.GetComponent<Image>();
        fill.color = new Color(0.72f, 0.035f, 0.055f, 1f);
        fill.raycastTarget = false;

        slider = barObject.GetComponent<Slider>();
        slider.minValue = 0f;
        slider.maxValue = 1f;
        slider.value = 1f;
        slider.fillRect = fillRect;
        slider.targetGraphic = background;
        slider.direction = Slider.Direction.LeftToRight;
        slider.transition = Selectable.Transition.None;
        slider.interactable = false;
    }

    private void CriarTextoVida(Transform parent)
    {
        healthText = CriarTexto("HP do Boss", parent);
        RectTransform textRect = (RectTransform)healthText.transform;
        ConfigurarLarguraCentral(textRect, BarHeight, BarBottomOffset, 0.5f);
        healthText.alignment = TextAlignmentOptions.Center;
        healthText.fontSize = 19f;
        healthText.fontStyle = FontStyles.Bold;
    }

    private void CriarNomeBoss(Transform parent)
    {
        TMP_Text bossName = CriarTexto("Nome do Boss", parent);
        RectTransform nameRect = (RectTransform)bossName.transform;
        ConfigurarLarguraCentral(nameRect, BossNameHeight, BossNameOffset, 0f);
        nameRect.anchoredPosition = new Vector2(4f, BossNameOffset);
        bossName.text = boss.gameObject.name;
        bossName.alignment = TextAlignmentOptions.BottomLeft;
        bossName.fontSize = 23f;
        bossName.fontStyle = FontStyles.Bold;
    }

    private static TMP_Text CriarTexto(string objectName, Transform parent)
    {
        GameObject textObject = new GameObject(
            objectName,
            typeof(RectTransform),
            typeof(CanvasRenderer),
            typeof(TextMeshProUGUI));
        textObject.transform.SetParent(parent, false);

        TMP_Text text = textObject.GetComponent<TMP_Text>();
        text.color = Color.white;
        text.raycastTarget = false;
        text.textWrappingMode = TextWrappingModes.NoWrap;
        text.outlineColor = Color.black;
        text.outlineWidth = 0.18f;
        return text;
    }

    private static void ConfigurarLarguraCentral(
        RectTransform rectTransform,
        float height,
        float bottomOffset,
        float pivotX)
    {
        rectTransform.anchorMin = new Vector2(0.25f, 0f);
        rectTransform.anchorMax = new Vector2(0.75f, 0f);
        rectTransform.pivot = new Vector2(pivotX, 0f);
        rectTransform.sizeDelta = new Vector2(0f, height);
        rectTransform.anchoredPosition = new Vector2(0f, bottomOffset);
    }
}



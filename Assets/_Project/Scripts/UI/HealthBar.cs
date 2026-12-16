using UnityEngine;
using UnityEngine.UI;

public class HealthBar : MonoBehaviour
{
    [Header("Referencias")]
    public Health health;
    public Slider slider;

#if UNITY_EDITOR
    private void OnValidate()
    {
        if (Application.isPlaying)
            return;

        UnityEditor.EditorApplication.delayCall -= ValidarReferencias;
        UnityEditor.EditorApplication.delayCall += ValidarReferencias;
    }

    private void ValidarReferencias()
    {
        if (this == null || Application.isPlaying)
            return;

        if (health == null || slider == null)
            Debug.LogError("HealthBar precisa de Health e Slider.", this);
    }
#endif

    private void OnEnable()
    {
        if (health == null || slider == null)
        {
            Debug.LogError("HealthBar precisa de Health e Slider.", this);
            return;
        }

        slider.minValue = 0f;
        slider.maxValue = 1f;
        health.OnChanged.AddListener(Atualizar);
        Atualizar(health.Current, health.maxHealth);
    }

    private void OnDisable()
    {
        if (health != null)
            health.OnChanged.RemoveListener(Atualizar);
    }

    private void Atualizar(int current, int maximum)
    {
        slider.value = maximum > 0 ? (float)current / maximum : 0f;
    }
}

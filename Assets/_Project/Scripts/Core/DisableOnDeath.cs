using UnityEngine;

[RequireComponent(typeof(Health))]
public class DisableOnDeath : MonoBehaviour
{
    private Health health;

#if UNITY_EDITOR
    private void OnValidate()
    {
        if (GetComponent<Health>() == null)
            Debug.LogError("DisableOnDeath precisa de Health no mesmo objeto.", this);
    }
#endif

    private void OnEnable()
    {
        if (!Application.isPlaying)
            return;

        health = GetComponent<Health>();
        if (health == null)
        {
            Debug.LogError("DisableOnDeath precisa de Health no mesmo objeto.", this);
            return;
        }

        health.OnDeath.AddListener(Desativar);
    }

    private void OnDisable()
    {
        if (health == null)
            return;

        health.OnDeath.RemoveListener(Desativar);
        health = null;
    }

    private void Desativar()
    {
        gameObject.SetActive(false);
    }
}

using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerCombat : MonoBehaviour
{
    [Header("Referências")]
    public Animator animator;
    public Transform hitPoint;
    public Transform firePoint;
    public GameObject lightPulsePrefab;

    [Header("Combate")]
    public LayerMask enemyLayer;
    public int meleeDamage = 20;
    public float meleeRadius = 0.8f;
    public float pulseCooldown = 2f;
    public float pulseSpeed = 18f;

    private InputAction attackAction;
    private InputAction pulseAction;
    private float nextPulseTime;

    private void Awake()
    {
        if (InputSystem.actions == null)
        {
            Debug.LogError("Nenhum asset de Input Actions está configurado.", this);
            return;
        }

        attackAction = InputSystem.actions.FindAction("Attack", false);
        pulseAction = InputSystem.actions.FindAction("Pulse", false);

        if (attackAction == null)
            Debug.LogError("A ação Attack não foi encontrada.", this);
        if (pulseAction == null)
            Debug.LogError("A ação Pulse não foi encontrada.", this);
    }

    private void OnEnable()
    {
        if (attackAction != null)
            attackAction.Enable();
        if (pulseAction != null)
            pulseAction.Enable();
    }

    private void OnDisable()
    {
        if (attackAction != null)
            attackAction.Disable();
        if (pulseAction != null)
            pulseAction.Disable();
    }

    private void Update()
    {
        if (attackAction != null && attackAction.WasPerformedThisFrame())
        {
            if (animator == null)
                Debug.LogError("PlayerCombat precisa de Animator.", this);
            else
                animator.SetTrigger("Attack");
        }

        if (pulseAction != null && pulseAction.WasPerformedThisFrame())
            AtirarPulso();
    }

    public void DealMeleeDamage()
    {
        if (hitPoint == null)
        {
            Debug.LogError("PlayerCombat precisa de HitPoint para causar dano corpo a corpo.", this);
            return;
        }

        if (enemyLayer.value == 0)
        {
            Debug.LogError("PlayerCombat não tem a layer Enemy configurada.", this);
            return;
        }

        Collider[] hits = Physics.OverlapSphere(
            hitPoint.position,
            meleeRadius,
            enemyLayer,
            QueryTriggerInteraction.Ignore);
        HashSet<Health> damagedTargets = new HashSet<Health>();
        bool missingHealth = false;

        foreach (Collider hit in hits)
        {
            Health health = hit.GetComponentInParent<Health>();
            if (health == null)
            {
                missingHealth = true;
                continue;
            }

            if (damagedTargets.Add(health))
                health.TakeDamage(meleeDamage);
        }

        if (missingHealth)
            Debug.LogWarning("Um collider na layer Enemy não possui Health.", this);
    }

    private void AtirarPulso()
    {
        if (!QuestFlags.HasLightPulse || Time.time < nextPulseTime)
            return;

        if (firePoint == null || lightPulsePrefab == null)
        {
            Debug.LogError("PlayerCombat precisa de FirePoint e do prefab LightPulse.", this);
            return;
        }

        GameObject pulse = Instantiate(lightPulsePrefab, firePoint.position, firePoint.rotation);
        Rigidbody body = pulse.GetComponent<Rigidbody>();
        if (body == null)
        {
            Debug.LogError("O prefab LightPulse precisa de Rigidbody.", pulse);
            Destroy(pulse);
            return;
        }

        body.linearVelocity = firePoint.forward * pulseSpeed;
        nextPulseTime = Time.time + pulseCooldown;
    }
}

using UnityEngine;

public class LegDamage : MonoBehaviour
{
    public float maxHealth;
    public float currentHealth;
    public ZombieHealth zombieHealth;

    public float damage;
    public bool wasHit;

    private Rigidbody rb;
    private Vector3 hitDirection;
    private float hitForce;

    [Header("Leg states")]
    public GameObject damagedState;
    public GameObject severelyDamagedState;
    public GameObject normalState;

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
    }

    private void Start()
    {
        if (currentHealth <= 0f)
        {
            currentHealth = maxHealth;
        }

        SetLegState(normalState);
    }

    public void ReceiveDamage(float damageAmount, Vector3 direction, float forceAmount)
    {
        damage += damageAmount;
        hitDirection = direction;
        hitForce = forceAmount;
        wasHit = true;
    }

    private void Update()
    {
        if (!wasHit)
        {
            return;
        }

        currentHealth -= damage;

        if (zombieHealth != null)
        {
            zombieHealth.ApplyDamage(damage, rb, hitDirection, hitForce);
        }

        wasHit = false;
        damage = 0f;

        if (currentHealth <= 0f)
        {
            SetLegState(severelyDamagedState);

            // Нога полностью разрушена — сообщаем зомби, что пора
            // переключаться на ползание. zombieHealth сам решит, не
            // вызывать ли это повторно и как передать это в AiScript.
            if (zombieHealth != null)
            {
                zombieHealth.NotifyLegDestroyed();
            }
        }
        else if (currentHealth < maxHealth)
        {
            SetLegState(damagedState);
            if (zombieHealth != null)
            {
                zombieHealth.NotifyLegDestroyed();
            }
        }
    }

    private void SetLegState(GameObject activeState)
    {
        if (normalState != null)
        {
            normalState.SetActive(normalState == activeState);
        }

        if (damagedState != null)
        {
            damagedState.SetActive(damagedState == activeState);
        }

        if (severelyDamagedState != null)
        {
            severelyDamagedState.SetActive(severelyDamagedState == activeState);
        }
    }
}
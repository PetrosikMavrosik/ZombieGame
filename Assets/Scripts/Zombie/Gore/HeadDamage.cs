using UnityEngine;

public class HeadDamage : MonoBehaviour
{
    public float maxHealth;
    public float currentHealth;
    public ZombieHealth zombieHealth;

    public float damage;
    public bool wasHit;
    private bool isDestroyed;

    private Rigidbody rb;
    private Vector3 hitDirection;
    private float hitForce;

    [Header("Head states")]
    public GameObject damagedState;
    public GameObject destroyedState;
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

        SetHeadState(normalState);
    }

    public void ReceiveDamage(float damageAmount, Vector3 direction, float forceAmount)
    {
        if (isDestroyed)
        {
            return;
        }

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

        bool wasFullHealth = currentHealth >= maxHealth;
        currentHealth -= damage;

        if (zombieHealth != null)
        {
            zombieHealth.ApplyDamage(damage, rb, hitDirection, hitForce);
        }

        wasHit = false;
        damage = 0f;

        if (currentHealth <= 0f)
        {
            isDestroyed = true;
            bool wasDestroyedBySingleHit = wasFullHealth;
            SetHeadState(wasDestroyedBySingleHit ? destroyedState : damagedState);

            if (zombieHealth != null)
            {
                zombieHealth.Die();
            }
        }
    }

    private void SetHeadState(GameObject activeState)
    {
        if (normalState != null)
        {
            normalState.SetActive(normalState == activeState);
        }

        if (damagedState != null)
        {
            damagedState.SetActive(damagedState == activeState);
        }

        if (destroyedState != null)
        {
            destroyedState.SetActive(destroyedState == activeState);
        }
    }
}
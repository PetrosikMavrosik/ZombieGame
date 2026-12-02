using UnityEngine;

public class ZombieHealth : MonoBehaviour
{
    [Header("Health Settings")]
    public float maxHealth = 100;
    public float currentHealth;

    [Header("Scripts")]
    public RagdollController ragdollController;
    public AiScript aiScript;


    public bool isDead;
    private Rigidbody lastHitRigidbody;
    private Vector3 lastHitDirection;
    private float lastHitForce;

    [Header("DisableGoreScripts")]
    public LimbsDamage[] limbsDamage;
    public HeadDamage headDamage;
    public LegDamage[] legDamage;

    // Корень зомби: объект, на котором висит AiScript (родитель ZombieFull).
    // Именно его нужно удалять, иначе после зомби остаётся пустой клон.
    // Если AiScript не назначен, используем текущий объект.
    private GameObject Root
    {
        get { return aiScript != null ? aiScript.gameObject : gameObject; }
    }

    void Start()
    {
        currentHealth = maxHealth;
    }

    void Update()
    {
        if (currentHealth <= 0)
        {
            Die();
        }
    }


    public void ApplyDamage(float damageAmount, Rigidbody hitRigidbody, Vector3 hitDirection, float forceAmount)
    {
        currentHealth -= damageAmount;
        lastHitRigidbody = hitRigidbody;
        lastHitDirection = hitDirection;
        lastHitForce = forceAmount;
    }

    public void Die()
    {
        if (isDead)
        {
            return;
        }

        isDead = true;

        if (ragdollController != null)
        {
            // Если зомби уже полз (ноги разрушены) — не придаём толчок
            // от последнего попадания, чтобы не было резкого прыжка
            // из-за застрявших в полу ног.
            float appliedForce = (aiScript != null && aiScript.IsCrawling) ? 0f : lastHitForce;
            ragdollController.EnableRagdoll(lastHitRigidbody, lastHitDirection, appliedForce);
        }

        if (RagdollManager.Instance != null)
        {
            RagdollManager.Instance.RegisterRagdoll(Root);
        }

        float despawnTime = Random.Range(30f, 40f);
        Invoke(nameof(DespawnRagdoll), despawnTime);

        DisableGore();
        Debug.Log("Zombie is dead!");

        if (ManagerZombie.Instance != null)
        {
            ManagerZombie.Instance.aliveCount--;
            ManagerZombie.Instance.zombieCounterUI.updateZombieCount();
        }
    }


    private void DespawnRagdoll()
    {
        if (RagdollManager.Instance != null)
        {
            RagdollManager.Instance.UnregisterRagdoll(Root);
        }

        Destroy(Root);
    }



    private void DisableGore()
    {
        if (limbsDamage != null)
        {
            foreach (var limb in limbsDamage)
            {
                if (limb != null)
                {
                    limb.enabled = false;
                }

            }
        }
        if (headDamage != null)
        {
            headDamage.enabled = false;
        }
        if (legDamage != null)
        {
            foreach (var leg in legDamage)
            {
                if (leg != null)
                {
                    leg.enabled = false;
                }
            }
        }

    }
    public void NotifyLegDestroyed()
    {
        if (aiScript != null)
        {
            aiScript.SetCrawling();
        }
    }
}
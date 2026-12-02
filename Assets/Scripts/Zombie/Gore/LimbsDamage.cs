using UnityEngine;

public class LimbsDamage : MonoBehaviour
{
    public float maxHealth;
    public float currentHealth;
    public ZombieHealth zombieHealth;

    public float damage;
    public bool wasHit;
    public bool isTorso;
    public bool isLeftArm;
    public bool torsoDamaged;
    public bool torsoHasHole;
    public bool leftArmDestroyed;
    public bool rightArmDestroyed;
    public bool armDestroyed;
    private bool torsoStateLocked;

    private Rigidbody rb;
    private Vector3 hitDirection;
    private float hitForce;

    [Header("Arm states")]
    public GameObject FullState;
    public GameObject damagedState;

    [Header("Torso states")]
    public LimbsDamage torsoDamage;
    public GameObject torsoNormalState;
    public GameObject torsoBothHeavyDamageState;
    public GameObject torsoDamageHoleState;
    public GameObject torsoDamagedHoleLeftHandState;
    public GameObject torsoDamagedHoleRightHandState;
    public GameObject torsoLeftHandHeavyDamageState;
    public GameObject torsoRightHandHeavyDamageState;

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

        UpdateDamageState();
    }

    public void ReceiveDamage(float damageAmount, Vector3 direction, float forceAmount)
    {
        damage += damageAmount;
        hitDirection = direction;
        hitForce = forceAmount;
        wasHit = true;
    }

    public void Update()
    {
        if (wasHit)
        {
            bool wasFullHealth = currentHealth >= maxHealth;
            currentHealth -= damage;
            if (zombieHealth != null)
            {
                zombieHealth.ApplyDamage(damage, rb, hitDirection, hitForce);
            }

            bool wasDestroyedBySingleHit = !isTorso && wasFullHealth && currentHealth <= 0f;

            if (isTorso && currentHealth < maxHealth * 0.5f)
            {
                torsoHasHole = true;
            }

            wasHit = false;
            damage = 0f;

            if (wasDestroyedBySingleHit)
            {
                armDestroyed = true;
                SetArmState(false, false);

                if (torsoDamage != null)
                {
                    torsoDamage.NotifyArmDestroyed(isLeftArm);
                }
            }
            else if (isTorso)
            {
                UpdateTorsoState();
            }
            else
            {
                UpdateArmState();
            }
        }
    }

    private void UpdateArmState()
    {
        bool isDamaged = currentHealth <= 0f;
        SetArmState(!isDamaged, isDamaged);
    }

    private void SetArmState(bool fullStateActive, bool damagedStateActive)
    {
        if (FullState != null)
        {
            FullState.SetActive(fullStateActive);
        }

        if (damagedState != null)
        {
            damagedState.SetActive(damagedStateActive);
        }
    }

    private void UpdateDamageState()
    {
        if (isTorso)
        {
            UpdateTorsoState();
        }
        else if (!armDestroyed)
        {
            UpdateArmState();
        }
    }

    public void NotifyArmDestroyed(bool leftArm)
    {
        if (!isTorso || torsoStateLocked)
        {
            return;
        }

        if (leftArm)
        {
            leftArmDestroyed = true;
        }
        else
        {
            rightArmDestroyed = true;
        }

        UpdateTorsoState();

        if (torsoHasHole)
        {
            torsoStateLocked = true;
        }
    }

    public void UpdateTorsoState()
    {
        if (!isTorso)
        {
            return;
        }

        if (torsoStateLocked)
        {
            return;
        }

        GameObject activeState = torsoNormalState;

        if (leftArmDestroyed && rightArmDestroyed && !torsoHasHole)
        {
            activeState = torsoBothHeavyDamageState;
        }
        else if (torsoHasHole)
        {
            if (leftArmDestroyed)
            {
                activeState = torsoDamagedHoleLeftHandState;
                zombieHealth.Die();
            }
            else if (rightArmDestroyed)
            {
                activeState = torsoDamagedHoleRightHandState;
                zombieHealth.Die();
            }
            else
            {
                activeState = torsoDamageHoleState;
                zombieHealth.Die();
            }
        }
        else if (leftArmDestroyed)
        {
            activeState = torsoLeftHandHeavyDamageState;
        }
        else if (rightArmDestroyed)
        {
            activeState = torsoRightHandHeavyDamageState;
        }

        SetTorsoState(activeState);

        if (leftArmDestroyed && rightArmDestroyed && !torsoHasHole)
        {
            torsoStateLocked = true;
        }
        else if (torsoHasHole && (leftArmDestroyed || rightArmDestroyed))
        {
            torsoStateLocked = true;
        }
    }

    private void SetTorsoState(GameObject activeState)
    {
        GameObject[] torsoStates =
        {
            torsoNormalState,
            torsoBothHeavyDamageState,
            torsoDamageHoleState,
            torsoDamagedHoleLeftHandState,
            torsoDamagedHoleRightHandState,
            torsoLeftHandHeavyDamageState,
            torsoRightHandHeavyDamageState
        };

        foreach (GameObject torsoState in torsoStates)
        {
            if (torsoState != null)
            {
                torsoState.SetActive(torsoState == activeState);
            }
        }
    }
}
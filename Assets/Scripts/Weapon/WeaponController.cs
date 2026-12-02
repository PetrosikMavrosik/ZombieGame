using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem; // Важно для работы InputValue

public class WeaponController : MonoBehaviour
{
    private CameraBobRecoilEffect recoilEffect;
    private WeaponSwitcher weaponSwitcher;

    public LimbsDamage limbsDamage;
    public WeaponData weaponData;
    public Camera playerCamera;
    public Animator animator;

    private float nextFireTime = 0f;
    private bool isReloading = false;

    private bool IsSwitching => weaponSwitcher != null && weaponSwitcher.IsSwitching;

    private void reserveammoplus()
    {
        weaponData.reserveAmmo += 50;
    }

    private void Awake()
    {
        if (animator == null)
        {
            animator = GetComponentInChildren<Animator>();
        }

        // Клонируем ScriptableObject, чтобы у каждого оружия
        // был свой независимый счётчик патронов.
        if (weaponData != null)
        {
            weaponData = Instantiate(weaponData);
        }
    }

    // При выключении оружия (смена на другое) отменяем перезарядку,
    // иначе isReloading останется true и оружие будет заблокировано.
    private void OnDisable()
    {
        StopAllCoroutines();
        isReloading = false;
    }

    private void Start()
    {
        recoilEffect = FindFirstObjectByType<CameraBobRecoilEffect>();
        weaponSwitcher = FindFirstObjectByType<WeaponSwitcher>();
        //InitializeWeaponState();
    }

    private void InitializeWeaponState()
    {
        if (weaponData == null)
        {
            return;
        }

        if (weaponData.currentAmmo <= 0 && weaponData.reserveAmmo > 0)
        {
            weaponData.currentAmmo = Mathf.Min(weaponData.magazineSize, weaponData.reserveAmmo);
            weaponData.reserveAmmo -= weaponData.currentAmmo;
        }
    }

    // Возвращаем InputValue, чтобы подружиться с Broadcast Messages
    public void OnShoot(InputValue value)
    {
        // Проверяем, что кнопка мыши была именно НАЖАТА, а не отпущена
        if (value != null && value.isPressed)
        {
            Attack();
        }
    }

    // Возвращаем InputValue для перезарядки
    public void OnReload(InputValue value)
    {
        if (value != null && value.isPressed)
        {
            Reload();
        }
    }

    public void Attack()
    {
        if (!isActiveAndEnabled)
        {
            return;
        }

        if (playerCamera == null)
        {
            playerCamera = Camera.main;
            if (playerCamera == null)
            {
                return;
            }
        }

        // Нельзя стрелять во время перезарядки и доставания оружия
        if (isReloading || IsSwitching)
        {
            return;
        }

        if (weaponData == null)
        {
            Debug.LogWarning("WeaponController: WeaponData is missing");
            return;
        }
        if (weaponData.currentAmmo <= 0)
        {
            Reload();
            return;
        }

        if (Time.time < nextFireTime)
        {
            return;
        }
        nextFireTime = Time.time + weaponData.fireRate;
        weaponData.currentAmmo--;

        if (animator != null)
        {
            animator.SetTrigger("Shoot");
        }
        else
        {
            Debug.LogWarning("Нету аниматора блять");
        }

        for (int i = 0; i < weaponData.bulletsPerShot; i++)
        {
            FireSingleBullet();
        }
        if (recoilEffect != null)
        {
            recoilEffect.AddRecoil(weaponData.recoilAngle);
        }
    }

    public void Reload()
    {
        if (!isActiveAndEnabled)
        {
            return;
        }

        if (weaponData == null)
        {
            Debug.LogWarning("Без даты");
            return;
        }

        if (isReloading)
        {
            return;
        }

        if (IsSwitching)
        {
            Debug.Log("Нельзя перезарядить, пока оружие переключается");
            return;
        }

        if (weaponData.currentAmmo >= weaponData.magazineSize)
        {
            Debug.Log("Полный магазин");
            return;
        }

        if (weaponData.reserveAmmo <= 0)
        {
            Debug.Log("Кончились патроны совсем");
            return;
        }

        isReloading = true;
        Debug.Log("перезарядка");

        if (animator != null)
        {
            animator.SetTrigger("Reload");
        }

        StartCoroutine(ReloadRoutine());
    }

    private IEnumerator ReloadRoutine()
    {
        yield return new WaitForSeconds(weaponData.reloadTime);

        int neededAmmo = weaponData.magazineSize - weaponData.currentAmmo;
        int ammoToLoad = Mathf.Min(neededAmmo, weaponData.reserveAmmo);

        weaponData.currentAmmo += ammoToLoad;
        weaponData.reserveAmmo -= ammoToLoad;
        isReloading = false;
    }

    private void FireSingleBullet()
    {
        Vector3 direction = playerCamera.transform.forward;

        direction += new Vector3(
            Random.Range(-weaponData.spread, weaponData.spread),
            Random.Range(-weaponData.spread, weaponData.spread),
            0f
        ) * 0.01f;

        Ray ray = new Ray(playerCamera.transform.position, direction);
        RaycastHit hit;

        if (Physics.Raycast(ray, out hit, weaponData.maxDistance, ~0, QueryTriggerInteraction.Ignore))
        {
            if (BulletTrailVisualizer.Instance != null)
            {
                BulletTrailVisualizer.Instance.DrawTrail(ray.origin, hit.point);
            }

            float damage = CalculateDamage(hit.distance);

            // Толчок при попадании идёт в том же направлении, куда летела
            // пуля (direction), с силой из weaponData.hitForce.
            HeadDamage hitHeadDamage = hit.collider.GetComponent<HeadDamage>();

            if (hitHeadDamage == null)
            {
                hitHeadDamage = hit.collider.GetComponentInParent<HeadDamage>();
            }

            if (hitHeadDamage != null)
            {
                hitHeadDamage.ReceiveDamage(damage, direction, weaponData.hitForce);
                Debug.Log("Hit " + hit.collider.name + " in the head for " + damage + " damage");
                return;
            }

            LegDamage hitLegDamage = hit.collider.GetComponent<LegDamage>();

            if (hitLegDamage == null)
            {
                hitLegDamage = hit.collider.GetComponentInParent<LegDamage>();
            }

            if (hitLegDamage != null)
            {
                hitLegDamage.ReceiveDamage(damage, direction, weaponData.hitForce);
                Debug.Log("Hit " + hit.collider.name + " in the leg for " + damage + " damage");
                return;
            }

            LimbsDamage hitLimbsDamage = hit.collider.GetComponent<LimbsDamage>();

            if (hitLimbsDamage == null)
            {
                hitLimbsDamage = hit.collider.GetComponentInParent<LimbsDamage>();
            }

            if (hitLimbsDamage != null)
            {
                hitLimbsDamage.ReceiveDamage(damage, direction, weaponData.hitForce);
            }

            Debug.Log("Hit " + hit.collider.name + " for " + damage + " damage");
        }
        else
        {
            if (BulletTrailVisualizer.Instance != null)
            {
                BulletTrailVisualizer.Instance.DrawTrail(ray.origin, ray.origin + ray.direction.normalized * weaponData.maxDistance);
            }
        }
    }

    private float CalculateDamage(float distance)
    {
        if (distance <= weaponData.falloffStartDistance)
        {
            return weaponData.maxDamage;
        }

        float t = Mathf.InverseLerp(weaponData.falloffStartDistance, weaponData.maxDistance, distance);
        return Mathf.Lerp(weaponData.maxDamage, weaponData.minDamage, t);
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.T))
        {
            reserveammoplus();
        }
    }
}
using UnityEngine;

[CreateAssetMenu(fileName = "New Weapon", menuName = "Weapons/Weapon Data")]
public class WeaponData : ScriptableObject
{
    [Header("Recoil")]
    public float recoilAngle = 1.5f; // на сколько градусов подбрасывает камеру
    
    [Header("Damage")]
    public float maxDamage = 30f;
    public float minDamage = 5f;
    public float falloffStartDistance = 10f;
    public float maxDistance = 50f;
    public float hitForce = 15f;

    [Header("Firing")]
    public float fireRate = 0.2f; // время между выстрелами
    public int bulletsPerShot = 1;
    public float spread = 0f; // в градусах
    public int penetration = 1; // сколько целей пробивает один луч

    [Header("Ammo")]
    public int magazineSize = 12;
    public int currentAmmo = 12;
    public int reserveAmmo = 48; 
    public float reloadTime = 1.83f; // время перезарядки в секундах 
}
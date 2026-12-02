using UnityEngine;
using TMPro;

public class AmmoScriprs : MonoBehaviour
{
    private WeaponData weaponData;
    public TextMeshProUGUI ammoText;

    void Update()
    {
        if (weaponData == null)
        {
            return;
        }

        ammoText.text = weaponData.currentAmmo + "/" + weaponData.reserveAmmo;
    }

    public void SetWeaponData(WeaponData newWeaponData)
    {
        weaponData = newWeaponData;
    }
}
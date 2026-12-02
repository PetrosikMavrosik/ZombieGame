using System.Collections;
using UnityEngine;

public class WeaponSwitcher : MonoBehaviour
{
    public AmmoScriprs ammoScript;
    public GameObject[] weapons;
    public float switchDelay = 1f; // запасное время, если не удалось узнать длину анимации

    public bool IsSwitching { get; private set; }

    private Animator[] weaponAnimators;
    private PoseSnapshot[] defaultPoses;
    private int currentIndex = -1;

    // Запоминает исходную позу всех костей оружия (до любых анимаций)
    // и умеет возвращать её. Это лечит "застывание" после прерванной анимации.
    private class PoseSnapshot
    {
        private readonly Transform[] bones;
        private readonly Vector3[] positions;
        private readonly Quaternion[] rotations;
        private readonly Vector3[] scales;

        public PoseSnapshot(Transform root)
        {
            bones = root.GetComponentsInChildren<Transform>(true);
            positions = new Vector3[bones.Length];
            rotations = new Quaternion[bones.Length];
            scales = new Vector3[bones.Length];

            for (int i = 0; i < bones.Length; i++)
            {
                positions[i] = bones[i].localPosition;
                rotations[i] = bones[i].localRotation;
                scales[i] = bones[i].localScale;
            }
        }

        public void Restore()
        {
            for (int i = 0; i < bones.Length; i++)
            {
                if (bones[i] == null)
                    continue;

                bones[i].localPosition = positions[i];
                bones[i].localRotation = rotations[i];
                bones[i].localScale = scales[i];
            }
        }
    }

    private void Awake()
    {
        weaponAnimators = new Animator[weapons.Length];
        defaultPoses = new PoseSnapshot[weapons.Length];

        for (int i = 0; i < weapons.Length; i++)
        {
            if (weapons[i] == null)
                continue;

            weaponAnimators[i] = weapons[i].GetComponentInChildren<Animator>(true);

            if (weaponAnimators[i] != null)
                defaultPoses[i] = new PoseSnapshot(weaponAnimators[i].transform);
        }
    }

    private void Start()
    {
        StartCoroutine(EquipWeapon(0));
    }

    private void Update()
    {
        if (IsSwitching)
            return;

        for (int i = 0; i < weapons.Length && i < 9; i++)
        {
            if (Input.GetKeyDown(KeyCode.Alpha1 + i))
            {
                StartCoroutine(EquipWeapon(i));
                break;
            }
        }
    }

    private IEnumerator EquipWeapon(int index)
    {
        if (index < 0 || index >= weapons.Length || weapons[index] == null)
            yield break;

        if (index == currentIndex)
            yield break;

        IsSwitching = true;

        // 1. Убираемое оружие: чистим триггеры и возвращаем кости в исходную позу,
        //    чтобы оно не осталось "замороженным" в позе перезарядки/выстрела
        if (currentIndex >= 0)
        {
            ClearTriggers(weaponAnimators[currentIndex]);
            RestorePose(currentIndex);
        }

        // 2. Переключаем активность
        for (int i = 0; i < weapons.Length; i++)
        {
            if (weapons[i] != null)
                weapons[i].SetActive(i == index);
        }

        currentIndex = index;

        // 3. Новое оружие: ещё раз гарантируем чистую исходную позу
        RestorePose(index);

        // 4. Обновляем патроны в UI (после SetActive, т.к. weaponData клонируется в Awake)
        WeaponController controller = weapons[index].GetComponent<WeaponController>();
        if (controller != null && ammoScript != null)
            ammoScript.SetWeaponData(controller.weaponData);

        // 5. Проигрываем Equip у нового оружия и ждём окончания
        Animator anim = weaponAnimators[index];
        float waitTime = switchDelay;

        if (anim != null)
        {
            ClearTriggers(anim);
            anim.Play("Equip", 0, 0f);
            anim.Update(0f); // сразу применяем первый кадр Equip

            yield return null; // даём аниматору кадр, чтобы войти в состояние Equip

            float length = anim.GetCurrentAnimatorStateInfo(0).length;
            if (length > 0f)
                waitTime = length;
        }

        yield return new WaitForSeconds(waitTime);

        // 6. Явно возвращаем в Idle, чтобы Shoot/Reload снова работали
        if (anim != null && currentIndex == index && weapons[index].activeInHierarchy)
        {
            ClearTriggers(anim);
            anim.CrossFadeInFixedTime("Idle", 0.1f, 0);
        }

        IsSwitching = false;
    }

    private void RestorePose(int index)
    {
        if (index < 0 || index >= defaultPoses.Length)
            return;

        if (defaultPoses[index] != null)
            defaultPoses[index].Restore();
    }

    private void ClearTriggers(Animator anim)
    {
        if (anim == null || !anim.gameObject.activeInHierarchy)
            return;

        foreach (AnimatorControllerParameter p in anim.parameters)
        {
            if (p.type == AnimatorControllerParameterType.Trigger)
                anim.ResetTrigger(p.name);
        }
    }
}
using UnityEngine;
using TMPro;

public class ZombieCounterUI : MonoBehaviour
{
    public TMP_Text zombieCountText;

   
    public void updateZombieCount()
    {
        if (ManagerZombie.Instance != null)
        {
            zombieCountText.text = "Zombies:" + ManagerZombie.Instance.aliveCount.ToString();
        }
    }
}

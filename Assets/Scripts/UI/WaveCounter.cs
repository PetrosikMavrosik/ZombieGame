using UnityEngine;
using TMPro;

public class WaveCounter : MonoBehaviour
{
    public TMP_Text waveCountText;

    public void updateWaveCount()
    {
        if (ManagerZombie.Instance != null)
        {
            waveCountText.text = "Wave:" + ManagerZombie.Instance.CurrentWave.ToString();
        }
    }
}

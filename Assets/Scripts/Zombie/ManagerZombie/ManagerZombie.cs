using System.Collections;
using UnityEngine;

public class ManagerZombie : MonoBehaviour
{
    public static ManagerZombie Instance;
    [Header("UI")]
    public ZombieCounterUI zombieCounterUI;
    public WaveCounter waveCounter;

    [Header("Спавн")]
    public GameObject zombiePrefab;
    public RespawnLogic[] spawnZones;

    [Header("Волны")]
    public int baseZombieCount = 5;
    public int zombiesPerWaveIncrease = 3;
    public int maxAlive = 20;
    public float spawnInterval = 1f;
    public float timeBetweenWaves = 5f;

    public int CurrentWave { get; private set; }

    public int aliveCount;
    private int toSpawn;

    private void Awake()
    {
        Instance = this;
    }

    private void Start()
    {
        StartCoroutine(WaveLoop());
    }

    private IEnumerator WaveLoop()
    {
        while (true)
        {
            CurrentWave++;
            waveCounter.updateWaveCount();
            toSpawn = baseZombieCount + (CurrentWave - 1) * zombiesPerWaveIncrease;

            // Создаём зомби, пока не создали всех для этой волны.
            while (toSpawn > 0)
            {
                if (aliveCount < maxAlive && SpawnOne())
                {
                    toSpawn--;
                    aliveCount++;
                    zombieCounterUI.updateZombieCount();
                }

                yield return new WaitForSeconds(spawnInterval);
            }

            // Ждём, пока игрок убьёт всех живых.
            while (aliveCount > 0)
            {
                yield return null;
            }

            yield return new WaitForSeconds(timeBetweenWaves);
        }
    }

    // Выбирает случайную зону и просит её создать зомби.
    // Возвращает true, только если зомби реально появился.
    private bool SpawnOne()
    {
        if (spawnZones == null || spawnZones.Length == 0)
        {
            return false;
        }

        RespawnLogic zone = spawnZones[Random.Range(0, spawnZones.Length)];
        return zone.SpawnZombie(zombiePrefab) != null;
    }

    // Вызывается из ZombieHealth.Die().
    public void OnZombieDied()
    {
        aliveCount = Mathf.Max(0, aliveCount - 1);
    }
}
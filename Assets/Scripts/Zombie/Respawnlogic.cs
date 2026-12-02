using UnityEngine;
using UnityEngine.AI;

[RequireComponent(typeof(BoxCollider))]
public class RespawnLogic : MonoBehaviour
{
    [Tooltip("Насколько далеко от случайной точки искать ближайшее место на NavMesh")]
    public float navMeshSearchDistance = 2f;

    private BoxCollider zone;

    private void Awake()
    {
        zone = GetComponent<BoxCollider>();
    }

    // Создаёт зомби в случайной точке зоны. Возвращает созданного
    // зомби или null, если подходящее место на NavMesh не нашлось.
    public GameObject SpawnZombie(GameObject zombiePrefab)
    {
        if (zombiePrefab == null)
        {
            Debug.LogWarning("RespawnLogic: не назначен префаб зомби", this);
            return null;
        }

        if (!TryGetSpawnPoint(out Vector3 spawnPoint))
        {
            return null;
        }

        return Instantiate(zombiePrefab, spawnPoint, Quaternion.identity);
    }

    public bool TryGetSpawnPoint(out Vector3 spawnPoint)
    {
        // Случайная точка в локальных координатах коробки. Высота
        // берётся по низу зоны, чтобы зомби не появлялись в воздухе.
        Vector3 local = new Vector3(
            Random.Range(-zone.size.x / 2f, zone.size.x / 2f),
            -zone.size.y / 2f,
            Random.Range(-zone.size.z / 2f, zone.size.z / 2f)
        ) + zone.center;

        // TransformPoint учитывает позицию, поворот и масштаб коробки.
        Vector3 world = zone.transform.TransformPoint(local);

        if (NavMesh.SamplePosition(world, out NavMeshHit hit, navMeshSearchDistance, NavMesh.AllAreas))
        {
            spawnPoint = hit.position;
            return true;
        }

        spawnPoint = world;
        Debug.LogWarning("RespawnLogic: рядом с точкой нет NavMesh, зомби не создан", this);
        return false;
    }
}
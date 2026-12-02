using UnityEngine;

public class BulletTrailVisualizer : MonoBehaviour
{
    public static BulletTrailVisualizer Instance;

    [Header("Включение/выключение")]
    public bool trailsEnabled = true;
    public KeyCode toggleKey = KeyCode.F1;

    [Header("Внешний вид")]
    public LineRenderer bulletTrailPrefab;
    public float trailDuration = 0.05f;

    private void Awake()
    {
        Instance = this;
    }

    private void Update()
    {
        if (Input.GetKeyDown(toggleKey))
        {
            trailsEnabled = !trailsEnabled;
            Debug.Log("Визуализация выстрелов: " + (trailsEnabled ? "включена" : "выключена"));
        }
    }

    public void DrawTrail(Vector3 start, Vector3 end)
    {
        if (!trailsEnabled || bulletTrailPrefab == null)
        {
            return;
        }

        LineRenderer trail = Instantiate(bulletTrailPrefab);
        trail.positionCount = 2;
        trail.SetPosition(0, start);
        trail.SetPosition(1, end);

        Destroy(trail.gameObject, trailDuration);
    }
}
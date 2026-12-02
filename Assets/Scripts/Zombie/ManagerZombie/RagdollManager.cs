using System.Collections.Generic;
using UnityEngine;

public class RagdollManager : MonoBehaviour
{
    public static RagdollManager Instance;

    public int maxRagdolls = 10;

    private List<GameObject> activeRagdolls = new List<GameObject>();

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
    }

    public void RegisterRagdoll(GameObject ragdoll)
    {
        activeRagdolls.Add(ragdoll);

        if (activeRagdolls.Count > maxRagdolls)
        {
            GameObject oldest = activeRagdolls[0];
            activeRagdolls.RemoveAt(0);

            if (oldest != null)
            {
                Destroy(oldest);
            }
        }
    }

    public void UnregisterRagdoll(GameObject ragdoll)
    {
        activeRagdolls.Remove(ragdoll);
    }
}
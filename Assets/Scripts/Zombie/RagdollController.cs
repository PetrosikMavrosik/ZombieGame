using UnityEngine;

public class RagdollController : MonoBehaviour
{
    [Header("Normal (non-ragdoll) control")]
    public Animator animator;

    private void Awake()
    {
        DisableRagdoll();

        int ragdollLayer = LayerMask.NameToLayer("RagdollParts");
        int playerLayer = LayerMask.NameToLayer("Player");
        
        Physics.IgnoreLayerCollision(ragdollLayer, playerLayer, true);
    }

    public void DisableRagdoll()
    {
        foreach (Rigidbody rb in GetComponentsInChildren<Rigidbody>())
        {
            rb.isKinematic = true;
        }

        if (animator != null) animator.enabled = true;
    }

    public void EnableRagdoll(Rigidbody hitRigidbody, Vector3 forceDirection, float forceAmount)
{
    if (animator != null) animator.enabled = false;

    int ragdollLayer = LayerMask.NameToLayer("RagdollParts");

    // true в конце — включая неактивные объекты, иначе выключенные
    // state-объекты (damagedState и т.д.) слой не поменяют.
    Transform[] allChildren = GetComponentsInChildren<Transform>(true);

    foreach (Transform t in allChildren)
    {
        t.gameObject.layer = ragdollLayer;
    }

    Rigidbody[] currentRigidbodies = GetComponentsInChildren<Rigidbody>();

    foreach (Rigidbody rb in currentRigidbodies)
    {
        rb.isKinematic = false;
    }

    if (hitRigidbody != null && forceDirection != Vector3.zero)
    {
        hitRigidbody.AddForce(forceDirection.normalized * forceAmount, ForceMode.Impulse);
    }
}
}
using UnityEngine;

public class AttackRangeTrigger : MonoBehaviour
{
    public AiScript aiScript;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            aiScript.SetPlayerInRange(true);
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            aiScript.SetPlayerInRange(false);
        }
    }
}
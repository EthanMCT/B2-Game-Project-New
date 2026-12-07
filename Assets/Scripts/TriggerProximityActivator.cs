using UnityEngine;

public class TriggerProximityActivator : MonoBehaviour
{
    public MonoBehaviour scriptToEnable;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            if (scriptToEnable != null)
                scriptToEnable.enabled = true;
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            if (scriptToEnable != null)
                scriptToEnable.enabled = false;
        }
    }
}

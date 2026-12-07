using UnityEngine;

public class TriggerTest : MonoBehaviour
{
    void OnTriggerEnter(Collider other)
    {
        Debug.Log($"[TEST] Trigger entered with: {other.name}, Layer: {other.gameObject.layer}");
    }
}

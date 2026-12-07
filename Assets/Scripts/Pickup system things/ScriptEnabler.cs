using UnityEngine;

public class ScriptEnabler : MonoBehaviour
{
    [Header("Activation Settings")]
    public int requiredValue;                 // Value to match GlobalVariables.itemStatus
    public MonoBehaviour targetScript;        // The script to enable/disable

    void Update()
    {
        if (targetScript != null)
        {
            targetScript.enabled = (GlobalVariables.itemStatus == requiredValue);
        }
    }
}
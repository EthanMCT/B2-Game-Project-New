using UnityEngine;

public class KinematicScriptToggle : MonoBehaviour
{
    public MonoBehaviour[] scriptsToToggle; // Assign scripts in the inspector
    private Rigidbody rb;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        UpdateScriptStates();
    }

    void Update()
    {
        // Continuously check and update if needed
        UpdateScriptStates();
    }

    void UpdateScriptStates()
    {
        if (rb != null)
        {
            bool isKinematic = rb.isKinematic;
            foreach (MonoBehaviour script in scriptsToToggle)
            {
                if (script != null)
                {
                    script.enabled = isKinematic;
                }
            }
        }
    }
}

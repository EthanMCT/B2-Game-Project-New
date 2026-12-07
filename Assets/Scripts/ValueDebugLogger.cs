using UnityEngine;

public class ValueDebugLogger : MonoBehaviour
{
    private ItemParentChecker parentChecker;

    void Start()
    {
        // Get the ItemParentChecker component from this GameObject
        parentChecker = GetComponent<ItemParentChecker>();
        
        if (parentChecker == null)
        {
            Debug.LogWarning("No ItemParentChecker component found on this GameObject.");
        }
    }

    void Update()
    {
        if (parentChecker != null)
        {
            Debug.Log($"valueIfHasParent = {parentChecker.valueIfHasParent}");
        }
    }
}

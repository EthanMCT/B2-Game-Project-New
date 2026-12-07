using UnityEngine;

public class ItemParentChecker : MonoBehaviour
{
    [Header("Target Parent")]
    public Transform specificParent; // The parent to check against

    [Header("Value Settings")]
    public int valueIfHasParent = 1; // The value to set when parent matches

    void Start()
    {
        GlobalVariables.itemStatus = 0;
    }

    void FixedUpdate()
    {
        if (transform.parent == specificParent)
        {
            GlobalVariables.itemStatus = valueIfHasParent;
        }
        else
        {
            GlobalVariables.itemStatus = 0;


        }
    }
}


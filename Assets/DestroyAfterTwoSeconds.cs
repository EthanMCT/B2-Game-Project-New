using UnityEngine;

public class DestroyAfterTwoSeconds : MonoBehaviour
{
    void Start()
    {
        Destroy(gameObject, 1f);
    }
}

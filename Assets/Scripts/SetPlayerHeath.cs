using UnityEngine;

public class SetPlayerHealth : MonoBehaviour
{
    public int health;

    void Start()
    {
        health = 100;
        Debug.Log("Player health set to: " + health);
    }
}

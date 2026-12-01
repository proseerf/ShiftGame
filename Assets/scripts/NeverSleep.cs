using UnityEngine;

// rigidbody naturally sleep without gravity, so scrip to keep them moveable
public class NeverSleep : MonoBehaviour
{
    void Start()
    {
        Rigidbody[] bodies = FindObjectsByType<Rigidbody>(FindObjectsSortMode.None);

        foreach (Rigidbody body in bodies)
        {
            body.sleepThreshold = 0f;
        }
    }
}

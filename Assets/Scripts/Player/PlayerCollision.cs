using UnityEngine;

public class PlayerCollision : MonoBehaviour
{
    private bool hasCollided = false;

    private void OnTriggerEnter(Collider other)
    {
        if (hasCollided)
            return;

        hasCollided = true;

        Debug.Log("Collided With : " + other.name);

        // Game Over
        // Explosion
        // Disable Controls
        // Show UI
    }
}
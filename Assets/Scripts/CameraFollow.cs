using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    public Transform player; // Reference to the player's transform

    void LateUpdate()
    {
        if (player != null)
        {
            // Update the camera's position to follow the player
            Vector3 newPosition = transform.position;
            newPosition.x = player.position.x;
            newPosition.y = player.position.y;
            transform.position = newPosition;
        }
    }
}

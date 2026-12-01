using UnityEngine;

public class PlayerCollision : MonoBehaviour
{
    private float OriginalMaxSpeed;
    private float OriginalCurrentSpeed;
    private bool onSpeedRoad = false;
    public PlayerMovement movement;

     void OnTriggerEnter(Collider other)
    {
         if (other.CompareTag("Speed") && !onSpeedRoad)
        {
        // Save the original speeds
            OriginalMaxSpeed = movement.MaxSpeed;
            OriginalCurrentSpeed = movement.MoveSpeed;

            Debug.Log("Original speeds: " + OriginalMaxSpeed + " | " + OriginalCurrentSpeed);
            onSpeedRoad = true;

            // Speed boost
            movement.MaxSpeed = 2000;
            movement.MoveSpeed = 2200;
        }
    }

     void OnTriggerStay(Collider other)
    {
        
          if (other.CompareTag("Speed") && onSpeedRoad)
        {
            movement.MaxSpeed = 2000;
            movement.MoveSpeed = 2200;
        }
    }
    
    void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Speed") && onSpeedRoad)
        {
            // Restore the original speeds
            movement.MaxSpeed = OriginalMaxSpeed;
            movement.MoveSpeed = OriginalCurrentSpeed;

            onSpeedRoad = false;

            Debug.Log("Restored speeds: " + OriginalMaxSpeed + " | " + OriginalCurrentSpeed);
        }
    }
}

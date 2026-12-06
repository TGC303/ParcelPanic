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
            
            onSpeedRoad = true;

            // Speed boost
            movement.MaxSpeed = 180;
            movement.MoveSpeed = 180;
        }
    }

     void OnTriggerStay(Collider other)
    {
        
          if (other.CompareTag("Speed") && onSpeedRoad)
        {
            movement.MaxSpeed = 180;
            movement.MoveSpeed = 180;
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
        }
    }
}

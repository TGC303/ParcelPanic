using System.Collections.Generic;
using UnityEngine;

public class PlayerWeight : MonoBehaviour
{
    public PlayerMovement playerMovement;
    public List<float> collectedParcels = new List<float>();
    public float totalWeight = 0f;

    public void AddWeight(float weight)
    {
        collectedParcels.Add(weight);
        totalWeight += weight;
        if (weight <= 25)
        {
            // Light parcel
            playerMovement.MoveSpeed -= weight * 0.005f;
            playerMovement.MaxSpeed -= weight * 0.005f;
        }
        else
        {
            // Heavy parcel
            playerMovement.MoveSpeed -= weight * 0.05f;
            playerMovement.MaxSpeed -= weight * 0.05f;
        }
        // Minimum speed limits
        playerMovement.MoveSpeed = Mathf.Max(20, playerMovement.MoveSpeed);
        playerMovement.MaxSpeed = Mathf.Max(20f, playerMovement.MaxSpeed);
        
        Debug.Log("Total weight: " + totalWeight + "kg");
    }
}
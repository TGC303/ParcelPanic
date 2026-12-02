using System.Collections.Generic;
using UnityEngine;

public class RemoveParcelWeight : MonoBehaviour
{
    public PlayerWeight pw;
    public PlayerMovement pm;
    public BigDropOff bgdropOff;
    public SmallDropOff smdropOff;
    
    public void SmallRemoveWeight()
    {
        // Find parcels between 5kg and 125kg
        List<float> availableParcels = pw.collectedParcels.FindAll(weight => weight >= 5 && weight <= 125);

        if (availableParcels.Count > 0)
        {
            // Randomly select a collected parcel
            float weight = availableParcels[Random.Range(0, availableParcels.Count)];
            pw.collectedParcels.Remove(weight);
            pw.totalWeight -= weight;
            pm.MoveSpeed += weight * 0.05f;
            pm.MaxSpeed += weight * 0.05f;
            smdropOff.Small_DropOff();
            Debug.Log("Parcel delivered: " + weight + "kg");
            Debug.Log("Total weight: " + pw.totalWeight + "kg");
        }
        else
        {
            Debug.Log("No suitable parcels to deliver");
        }
    }

    public void BigRemoveWeight()
    {
        // Find parcels between 126g and 250g
        List<float> availableParcels = pw.collectedParcels.FindAll(weight => weight >= 126 && weight <= 250);

        if (availableParcels.Count > 0)
        {
            // Randomly select a collected parcel
            float weight = availableParcels[Random.Range(0, availableParcels.Count)];
            pw.collectedParcels.Remove(weight);
            pw.totalWeight -= weight;
            pm.MoveSpeed += weight * 0.5f;
            pm.MaxSpeed += weight * 0.5f;
            bgdropOff.Big_DropOff();
            Debug.Log("Parcel delivered: " + weight + "kg");
            Debug.Log("Total weight: " + pw.totalWeight + "kg");
        }
        else
        {
            Debug.Log("No suitable parcels to deliver");
        }
    }
}

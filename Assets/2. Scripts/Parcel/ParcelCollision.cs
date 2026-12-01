using UnityEngine;

public class ParcelCollision : MonoBehaviour
{
    public ParcelWeight parcelKg;
    private bool collected = false;
    
    private void OnTriggerEnter(Collider other)
    {
        // 
        if (other.CompareTag("Player") && !collected)
        {
            // Stops Player from getting two of the same parcels
            collected = true;

            other.GetComponentInParent<PlayerWeight>().AddWeight(parcelKg.parcelWeight);
            Debug.Log("Parcel collected: " + parcelKg.parcelWeight + "kg");
            Destroy(gameObject);
        }
    }
}

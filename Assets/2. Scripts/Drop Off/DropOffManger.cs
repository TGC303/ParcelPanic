using UnityEngine;

public class DropOffManger : MonoBehaviour
{
    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player")&& gameObject.CompareTag("SmDropOff"))
        {
            other.GetComponentInParent<RemoveParcelWeight>().SmallRemoveWeight();
        }

        if (other.CompareTag("Player") && gameObject.CompareTag("BgDropOff"))
        {
            other.GetComponentInParent<RemoveParcelWeight>().BigRemoveWeight();
        }
    }
}

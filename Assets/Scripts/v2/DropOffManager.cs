using UnityEngine;

public class DropOffManager : MonoBehaviour
{

  
  void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            other.GetComponentInParent<VanWeight>().SmallRemoveWeight();
            
        }

          if (other.CompareTag("Player") && gameObject.CompareTag(("Bg_DropOff")))
        {
            other.GetComponentInParent<VanWeight>().BigRemoveWeight();
        }

    }
}

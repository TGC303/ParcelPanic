using UnityEngine;
using System.Collections;

public class DropOffManager : MonoBehaviour
{
       public Material OldMaterial;
     public Material NewMaterial;

  
  void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {

            other.GetComponentInParent<VanWeight>().SmallRemoveWeight();
            StartCoroutine(Coroutine());
        }

          if (other.CompareTag("Player") && gameObject.CompareTag(("Bg_DropOff")))
        {
            other.GetComponentInParent<VanWeight>().BigRemoveWeight();
            StartCoroutine(Coroutine());
        }
    }

   IEnumerator Coroutine()
    {
        GetComponent<Renderer>().material = NewMaterial;
        GetComponent<Collider>().enabled = false;
        yield return new WaitForSeconds(15f);
        GetComponent<Renderer>().material = OldMaterial;
        GetComponent<Collider>().enabled = true;
    }
}


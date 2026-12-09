using System.Collections;
using UnityEngine;

public class BigDropOff : MonoBehaviour
{
    public Material OldMaterial;
    public Material NewMaterial;
    private bool isDelivered = false;
    
    void OnTriggerEnter(Collider other)
    {
        //find the player & makes sure it has that tag and its not been delivered
        if (other.CompareTag("Player") && gameObject.CompareTag("BgDropOff") && !isDelivered)
        {
            other.GetComponentInParent<RemoveParcelWeight>().BigRemoveWeight(this);
        }
    }
    public void Big_DropOff()
    {
        isDelivered = true;
        StartCoroutine(Big_Coroutine());
    }
    
    IEnumerator Big_Coroutine()
    {
        GetComponent<Renderer>().material = NewMaterial;
        GetComponent<Collider>().enabled = false;
        yield return new WaitForSeconds(15f);
        GetComponent<Renderer>().material = OldMaterial;
        GetComponent<Collider>().enabled = true;
        isDelivered = false;
    }
}

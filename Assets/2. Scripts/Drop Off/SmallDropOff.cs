using System.Collections;
using UnityEngine;

public class SmallDropOff : MonoBehaviour
{
    public Material OldMaterial;
    public Material NewMaterial;
    private bool isDelivered = false;
    
    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player")&& gameObject.CompareTag("SmDropOff") && !isDelivered)
        {
            Debug.Log(isDelivered);
            other.GetComponentInParent<RemoveParcelWeight>().SmallRemoveWeight();
        }
    }
    public void Small_DropOff()
    {
        StartCoroutine(Small_Coroutine());
    }
    
    IEnumerator Small_Coroutine()
    {
        GetComponent<Renderer>().material = NewMaterial;
        GetComponent<Collider>().enabled = false;
        isDelivered = true;
        Debug.Log(isDelivered);
        yield return new WaitForSeconds(15f);
        GetComponent<Renderer>().material = OldMaterial;
        GetComponent<Collider>().enabled = true;
    }
}

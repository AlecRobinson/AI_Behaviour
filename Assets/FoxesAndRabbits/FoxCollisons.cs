using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class FoxCollisons : MonoBehaviour
{
    public List<Collider> rabbitsFound = new List<Collider>(); 

    public void OnTriggerEnter(Collider other)
    {
        if(other.gameObject.tag == "Rabbit")
        {
            rabbitsFound.Add(other);
        }
    }
    public void OnTriggerExit(Collider other)
    {
        if (other.gameObject.tag == "Rabbit")
        {
            rabbitsFound.Remove(other);
        }
    }
}

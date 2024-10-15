using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class FoxCollisons : MonoBehaviour
{
    public List<Collider> rabbitsFound = new List<Collider>(); 

    public void OnCollisionEnter(Collision collision)
    {
        if(collision.gameObject.tag == "Rabbit")
        {
            rabbitsFound.Add(collision.collider);
        }
    }
}

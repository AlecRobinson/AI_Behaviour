using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Collisions : MonoBehaviour
{
    public List<Vector3> bushFound = new List<Vector3>();
    public List<Vector3> foxFound = new List<Vector3>();

    public void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.tag == "Bush")
        {
            bushFound.Add(other.transform.position);
        }
        if (other.gameObject.tag == "Fox")
        {
            foxFound.Add(other.transform.position);
        }
    }
    public void OnTriggerExit(Collider other)
    {
        if (other.gameObject.tag == "Bush")
        {
            bushFound.Remove(other.transform.position);
        }
        if (other.gameObject.tag == "Fox")
        {
            foxFound.Add(other.transform.position);
        }
    }
}

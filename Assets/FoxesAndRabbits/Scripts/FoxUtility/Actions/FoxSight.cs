using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class FoxSight : MonoBehaviour
{
    private UserInterface UIScript;
    public float bestDist = 100;
    public GameObject bestRabbit;
    public GameObject bestFox;

    //Editable behaviour tree variables
    public int FOV = 60;
    public int distanceOfDetection = 60;

    private void Start()
    {
        UIScript = GameObject.FindGameObjectWithTag("UICanvas").GetComponent<UserInterface>();
    }

    private void Update()
    {
        //Fire raycast from rabbit in FOV cone
        RaycastHit hit;
        for (int i = 0; i < FOV; i++)
        {
            //Calculating angle of next ray
            Quaternion rotation = Quaternion.AngleAxis((-FOV / 2 + 1 * i), Vector2.up);
            Vector3 rayDir = rotation * transform.forward;

            //Draw ray to screen
            if (UIScript.FoxDetectionGizmosEnabled)
            {
                Debug.DrawRay(transform.position, rayDir * 5, Color.yellow);
            }

            if (Physics.Raycast(transform.position, rayDir, out hit, distanceOfDetection))
            {
                //Draw hit ray to screen in other colour
                if (UIScript.FoxDetectionGizmosEnabled)
                {
                    Debug.DrawRay(transform.position, rayDir * hit.distance, Color.red);
                }

                //Calculate to distance to object hit
                float dist = Vector3.Distance(transform.position, hit.transform.position);
                if (dist < distanceOfDetection)
                {
                    if (dist < bestDist)
                    {
                        if (hit.transform.gameObject.tag == "Rabbit")   //Checks if the object hit is the correct type of object
                        {
                            bestDist = dist;
                            bestRabbit = hit.transform.gameObject;
                        }
                    }
                }
            }
        }
    }
}


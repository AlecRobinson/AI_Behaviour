using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TheKiwiCoder;

public class RegrowBerries : MonoBehaviour
{
    public bool isBerries = false;
    public float countdownTime = 5f; // Set the duration of the timer in seconds.


    void Update()
    {
        //Regrows the berries on the bush
        if (countdownTime > 0)
        {
            countdownTime -= Time.deltaTime; // Reduce the timer each frame.
        }
        else
        {
            isBerries = true;
        }

        //Checks if it can display berries
        if (isBerries)
        {
            gameObject.transform.GetChild(5).gameObject.SetActive(true);
        }
        else 
        {
            gameObject.transform.GetChild(5).gameObject.SetActive(false);
        }

    }
}

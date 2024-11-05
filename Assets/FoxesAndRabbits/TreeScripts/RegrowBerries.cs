using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TheKiwiCoder;

public class RegrowBerries : MonoBehaviour
{
    public bool isBerries = false;
    private int berryCounter = 0;

    void Update()
    {
        
        if (berryCounter !> 600)
        {
            berryCounter++;
        }
        else
        {
            isBerries = true;
        }

        if (isBerries)
        {
            gameObject.transform.GetChild(5).gameObject.SetActive(true);
        }
    }
}

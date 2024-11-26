using System.Collections;
using System.Collections.Generic;
using TheKiwiCoder;
using UnityEngine;

public class Hole : MonoBehaviour
{

    public void OnTriggerEnter(Collider other)
    {
        //Checking if the rabbit is on the hole
        if (other.gameObject.transform.parent.GetComponent<BehaviourTreeRunner>() != null)
        {
            other.gameObject.transform.parent.GetComponent<BehaviourTreeRunner>().tree.blackboard.atHole = true;
        }
    }

    public void OnTriggerExit(Collider other)
    {
        //Remove if rabbit leaves hole
        if (other.gameObject.transform.parent.GetComponent<BehaviourTreeRunner>() != null)
        {
            other.gameObject.transform.parent.GetComponent<BehaviourTreeRunner>().tree.blackboard.atHole = false;
        }
    }
}

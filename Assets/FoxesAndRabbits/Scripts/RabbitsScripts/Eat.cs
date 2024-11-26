using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TheKiwiCoder;
using UnityEngine.AI;

public class Eat : ActionNode
{
    private NavMeshAgent agent;
    public float bestDist = 100;
    private GameObject closeBush;

    protected override void OnStart() {
        agent = context.gameObject.GetComponent<NavMeshAgent>();
        bestDist = 100;
    }

    protected override void OnStop() {
    }

    protected override State OnUpdate() {

        //Finding all bushes
        GameObject[] targets = GameObject.FindGameObjectsWithTag("Bush");
        if (targets != null)
        {
            for (int i = 0; i < targets.Length; i++)
            {
                //Checking for closest bush
                float dist = Vector3.Distance(agent.transform.position, targets[i].transform.position);
                if (dist < bestDist)
                {
                    bestDist = dist;
                    closeBush = targets[i];
                }
            }
        }

        if (closeBush == null)
        {
            Debug.Log("No bush found");
        }
        else if (closeBush.TryGetComponent<RegrowBerries>(out RegrowBerries script))
        {
            if(script.isBerries != false)
            {
                script.isBerries = false;
                script.countdownTime = 5;

                blackboard.hungry = false;
                blackboard.hungryCounter = 0;

                Debug.Log(context.agent + "Eaten");
                return State.Success;
            }
        }
        return State.Failure;
    }
}

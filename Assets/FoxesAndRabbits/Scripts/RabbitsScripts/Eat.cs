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

        GameObject[] targets = GameObject.FindGameObjectsWithTag("Bush");
        if (targets != null)
        {
            for (int i = 0; i < targets.Length; i++)
            {
                //float dist = (float)Math.Sqrt(Math.Pow((targets[i].transform.position.x - context.agent.transform.position.x), 2) + Math.Pow((targets[i].transform.position.y - context.agent.transform.position.y), 2));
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
                script.berryCounter = 0;

                blackboard.hungry = false;
                blackboard.hungryCounter = 0;

                Debug.Log(context.agent + "Eaten");
                return State.Success;
            }
        }
        return State.Failure;
    }
}

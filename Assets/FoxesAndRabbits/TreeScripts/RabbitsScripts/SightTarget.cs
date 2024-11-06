using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TheKiwiCoder;
using System;
using UnityEngine.AI;

public class SightTarget : ActionNode
{
    private NavMeshAgent agent;
    public string targetTag;
    public int lookDistance;

    public float bestDist = 100;
    public int closestTag;
    private GameObject bestTarget;

    protected override void OnStart() {
        agent = context.gameObject.GetComponent<NavMeshAgent>();
        bestDist = 100;
        bestTarget = null;
    }

    protected override void OnStop() {
    }

    protected override State OnUpdate() {
        GameObject[] targets = GameObject.FindGameObjectsWithTag(targetTag);
        if (targets != null)
        {
            for (int i = 0; i < targets.Length; i++)
            {
                //float dist = (float)Math.Sqrt(Math.Pow((targets[i].transform.position.x - context.agent.transform.position.x), 2) + Math.Pow((targets[i].transform.position.y - context.agent.transform.position.y), 2));
                float dist = Vector3.Distance(agent.transform.position, targets[i].transform.position);
                if (dist > lookDistance)
                {
                    return State.Failure;
                }
                if (dist < bestDist)
                {
                    bestDist = dist;
                    closestTag = i;
                    bestTarget = targets[i];
                }
            }
            if (bestTarget != null)
            {
   
                if (targetTag == "Fox")
                {
                    Vector3 moveDir = agent.transform.position - targets[closestTag].transform.position;

                    //transform.Translate(moveDir.normalized * speed * Time.deltaTime);

                    blackboard.moveToPosition.x = (moveDir.normalized.x);
                    blackboard.moveToPosition.z = (moveDir.normalized.z);
                    return State.Success;
                }
                else
                {
                    agent.SetDestination(bestTarget.transform.position);

                    if (!agent.pathPending && agent.remainingDistance <= agent.stoppingDistance)
                    {
                        return State.Success;
                    }

                    return State.Running;


                    //blackboard.moveToPosition.x = (targets[closestTag].transform.position.x);
                    //blackboard.moveToPosition.z = (targets[closestTag].transform.position.z);
                    //return State.Success;
                }
            }
        }
        return State.Failure;
    }
}

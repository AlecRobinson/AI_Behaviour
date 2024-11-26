using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TheKiwiCoder;
using System;
using UnityEngine.AI;
using Unity.VisualScripting;

public class SightTarget : ActionNode
{
    private NavMeshAgent agent;
    public string targetTag;
    public int lookDistance;

    public float bestDist = 100;
    private GameObject bestTarget;

    //Editable UI variables
    public int FOV = 60;
    public int distanceOfDetection = 60;

    protected override void OnStart() {
        agent = context.gameObject.GetComponent<NavMeshAgent>();
        bestDist = 100;
        bestTarget = null;
    }

    protected override void OnStop() {
    }

    protected override State OnUpdate()
    {
        GameObject[] targets = GameObject.FindGameObjectsWithTag(targetTag);
        if (targets != null)
        {
            RaycastHit hit;
            for (int i = 0; i < FOV; i++)
            {
                float currentAngle = -FOV / 2 + 1 * i;
                Quaternion rotation = Quaternion.AngleAxis(currentAngle, Vector2.up);
                Vector3 rayDirection = rotation * agent.transform.forward;

                Debug.DrawRay(agent.transform.position, rayDirection * 5, Color.yellow);

                if (Physics.Raycast(agent.transform.position, rayDirection, out hit, distanceOfDetection))
                {
                    Debug.DrawRay(agent.transform.position, rayDirection * hit.distance, Color.red);


                    float dist = Vector3.Distance(agent.transform.position, hit.transform.position);
                    if (dist > lookDistance)
                    {
                        return State.Failure;
                    }
                    if (dist < bestDist)
                    {
                        bestDist = dist;
                        bestTarget = hit.transform.gameObject;
                    }
                }
            }

            if (bestTarget != null)
            { 
                if (bestTarget.tag == "Fox")
                {
                    blackboard.closestFox = bestTarget;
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
                }
            }


            //for (int i = 0; i < targets.Length; i++)
            //{
            //    float dist = Vector3.Distance(agent.transform.position, targets[i].transform.position);
            //    if (dist > lookDistance)
            //    {
            //        return State.Failure;
            //    }
            //    if (dist < bestDist)
            //    {
            //        bestDist = dist;
            //        closestTag = i;
            //        bestTarget = targets[i];
            //    }
            //}
            //if (bestTarget != null)
            //{

            //    if (targetTag == "Fox")
            //    {
            //        blackboard.closestFox = bestTarget;
            //        return State.Success;
            //    }
            //    else
            //    {
            //        agent.SetDestination(bestTarget.transform.position);
            //        if (!agent.pathPending && agent.remainingDistance <= agent.stoppingDistance)
            //        {
            //            return State.Success;
            //        }
            //        return State.Running;
            //    }
            //}
        }
        return State.Failure;
    }
}

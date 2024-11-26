using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TheKiwiCoder;
using UnityEngine.AI;
using System;

public class RunFromFox : ActionNode
{
    NavMeshAgent agent;
    public float bestDist;

    protected override void OnStart()
    {
        agent = context.gameObject.GetComponent<NavMeshAgent>();
        bestDist = 0;
    }

    protected override void OnStop()
    {
    }

    protected override State OnUpdate()
    {
        //Runs away from fox
        if(blackboard.closestFox != null)
        {
            Vector3 normDir = (blackboard.closestFox.transform.position - agent.transform.position).normalized;
            normDir = Quaternion.AngleAxis(20, Vector3.up) * normDir;  //Adds a small angle so not to get stuck in corners

            agent.SetDestination(agent.transform.position - (normDir * 5));

            if (!agent.pathPending && agent.remainingDistance <= agent.stoppingDistance)
            {
                return State.Success;
            }
            return State.Running;
        }
        return State.Failure;
    }
}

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
    public int closestFox;

    protected override void OnStart()
    {
        bestDist = 0;
}

    protected override void OnStop()
    {
    }

    protected override State OnUpdate()
    {
        Collider[] foxFound = context.agent.GetComponentInChildren<Collisions>().foxFound.ToArray();
        if (foxFound.Length != 0)
        {
            for (int i = 0; i < foxFound.Length; i++)
            {
                float dist = (float)Math.Sqrt(Math.Pow((foxFound[i].transform.position.x - context.agent.transform.position.x), 2) + Math.Pow((foxFound[i].transform.position.y - context.agent.transform.position.y), 2));
                if (dist < bestDist)
                {
                    bestDist = dist;
                    closestFox = i;
                }
            }

            blackboard.rabbitSpeed = 7;
            blackboard.moveToPosition.x = (foxFound[closestFox].transform.position.x + (context.agent.transform.position.x * 2));
            blackboard.moveToPosition.z = (foxFound[closestFox].transform.position.z + (context.agent.transform.position.z * 2));
            return State.Success;
        }
        blackboard.rabbitSpeed = 3.5f;
        return State.Failure;
    }
}

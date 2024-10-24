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
        Vector3[] foxFound = context.agent.GetComponentInChildren<Collisions>().foxFound.ToArray();
        if (foxFound.Length != 0)
        {
            for (int i = 0; i < foxFound.Length; i++)
            {
                float dist = (float)Math.Sqrt(Math.Pow((foxFound[i].x - context.agent.transform.position.x), 2) + Math.Pow((foxFound[i].y - context.agent.transform.position.y), 2));
                if (dist < bestDist)
                {
                    bestDist = dist;
                    closestFox = i;
                }
            }
            
            
            blackboard.moveToPosition.x = -(foxFound[closestFox].x + 1);
            blackboard.moveToPosition.z = -(foxFound[closestFox].z + 1);
            return State.Success;
        }
        return State.Failure;
    }
}

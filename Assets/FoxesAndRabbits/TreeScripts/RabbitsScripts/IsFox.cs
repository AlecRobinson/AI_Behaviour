using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TheKiwiCoder;
using UnityEngine.AI;

public class IsFox : ActionNode
{
    NavMeshAgent agent;

    protected override void OnStart() 
    {
    }

    protected override void OnStop()
    {
    }

    protected override State OnUpdate()
    {
        Vector3[] foxFound = context.agent.GetComponentInChildren<Collisions>().foxFound.ToArray();
        if (foxFound.Length != 0)
        {
            int randBush = Random.Range(0, (foxFound.Length - 1));

            blackboard.moveToPosition.x = foxFound[randBush].x;
            blackboard.moveToPosition.z = foxFound[randBush].z;
            return State.Success;
        }
        return State.Failure;
    }
}

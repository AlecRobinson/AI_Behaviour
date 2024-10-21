using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TheKiwiCoder;
using UnityEngine.AI;

public class IsBush : ActionNode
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
        Vector3[] bushFound = context.agent.GetComponentInChildren<CollisionsBush>().bushFound.ToArray();
        if (bushFound.Length != 0)
        {
            int randBush = Random.Range(0, (bushFound.Length - 1));

            blackboard.moveToPosition.x = bushFound[randBush].x;
            blackboard.moveToPosition.z = bushFound[randBush].z;
            return State.Success;
        }
        return State.Failure;
    }
}

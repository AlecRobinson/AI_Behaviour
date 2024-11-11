using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TheKiwiCoder;
using UnityEngine.AI;

public class Repoduce : ActionNode
{
    private NavMeshAgent agent;

    protected override void OnStart()
    {
        agent = context.gameObject.GetComponent<NavMeshAgent>();
    }

    protected override void OnStop()
    {
    }

    protected override State OnUpdate()
    {
        
        return State.Failure;
    }
}

using System.Collections;
using System.Collections.Generic;
using TheKiwiCoder;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.UIElements;

public class RabbitWander : ActionNode
{
    NavMeshAgent agent;
    public Vector2 maxVal;
    public Vector2 minVal;

    protected override void OnStart()
    {
        //Gets wander sphere on rabbit and chooses a place to wander too
        SphereCollider wanderArea = context.agent.transform.Find("WanderCollider").GetComponent<SphereCollider>();
        maxVal = Vector2.one * wanderArea.radius;
        minVal = Vector2.one * -wanderArea.radius;
    }

    protected override void OnStop()
    {
    }

    protected override State OnUpdate()
    {
        //Tells rabbit to move to positon
        blackboard.moveToPosition.x = Random.Range(minVal.x, maxVal.y);
        blackboard.moveToPosition.z = Random.Range(minVal.x, maxVal.y);
        return State.Success;
    }
}

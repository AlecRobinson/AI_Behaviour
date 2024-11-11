using System.Collections;
using System.Collections.Generic;
using TheKiwiCoder;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.UIElements;

public class AISight : ActionNode
{
    NavMeshAgent agent;
    public float FOV = 90;

    protected override void OnStart()
    {
        Debug.Log(context.agent);
    }

    protected override void OnStop()
    {
    }

    protected override State OnUpdate()
    {
        Collider[] rabbitsFound = context.agent.GetComponentInChildren<FoxCollisons>().rabbitsFound.ToArray();
        if(rabbitsFound.Length != 0)
        {
            Debug.Log("1");
            //Vector3 direction = context.agent.transform.position - rabbitsFound[0].transform.position;
            //if(Mathf.Abs(Vector3.Angle(rabbitsFound[0].transform.forward, direction)) < FOV)
            //{
            //Debug.Log(context.agent.transform.position);
            //context.agent.SetDestination(context.agent.transform.position);
            //context.agent.destination = (context.agent.transform.position);
            //return State.Running;
            //}

            blackboard.moveToPosition.x = rabbitsFound[0].transform.position.x;
            blackboard.moveToPosition.z = rabbitsFound[0].transform.position.z;
            return State.Success;
        }

        return State.Failure;
    }
}

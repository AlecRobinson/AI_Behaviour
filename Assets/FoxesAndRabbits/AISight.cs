using System.Collections;
using System.Collections.Generic;
using TheKiwiCoder;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.UIElements;

public class AISight : ActionNode
{
    public GameObject player;
    NavMeshAgent agent;
    public float FOV;

    protected override void OnStart()
    {
        agent = player.GetComponent<NavMeshAgent>();
    }

    protected override void OnStop()
    {
    }

    protected override State OnUpdate()
    {
        Collider[] rabbitsFound = player.GetComponentInChildren<FoxCollisons>().rabbitsFound.ToArray();
        if(rabbitsFound.Length != 0)
        {
            Vector3 direction = player.transform.position - rabbitsFound[0].transform.position;
            if(Mathf.Abs(Vector3.Angle(rabbitsFound[0].transform.forward, direction)) < FOV)
            {
                agent.SetDestination(player.transform.position);
                return State.Success;
            }
        }

        return State.Failure;
    }
}

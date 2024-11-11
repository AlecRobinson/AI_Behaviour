using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TheKiwiCoder;
using UnityEngine.AI;
using UnityEngine.UIElements;

public class Hide : ActionNode
{
    private NavMeshAgent agent;
    public float duration = 2;
    public Vector3 teleportPos;
    public Vector3 holePos;

    public float cTime;
    public float startTime;

    protected override void OnStart() {
        agent = context.gameObject.GetComponent<NavMeshAgent>();
        startTime = Time.time;
        teleportPos = new Vector3 (-160, 0, 0);
        holePos = agent.transform.position;
        agent.transform.position = teleportPos;
    }

    protected override void OnStop() {

    }

    protected override State OnUpdate() {

        cTime = Time.time;

        if (Time.time - startTime > duration)
        {
            Debug.Log("correct");
            agent.transform.position = holePos;
            return State.Success;
        }
        return State.Running;
    }
}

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
    private int holeIndex;
    private int teleportHole;
    public float tolerance;

    public float cTime;
    public float startTime;

    protected override void OnStart() {
        agent = context.gameObject.GetComponent<NavMeshAgent>();
        startTime = Time.time;
    }

    protected override void OnStop() {

    }

    protected override State OnUpdate() {

        //cTime = Time.time;

        //if (Time.time - startTime > duration)
        //{
            Debug.Log("correct");
            GameObject[] targets = GameObject.FindGameObjectsWithTag("RabbitHole");
            if (targets != null)
            {
                for (int i = 0; i < targets.Length; i++)
                {
                    if (agent.transform.position.x < targets[i].transform.position.x - tolerance &&
                        agent.transform.position.y < targets[i].transform.position.y - tolerance &&
                        agent.transform.position.x > targets[i].transform.position.x + tolerance && 
                        agent.transform.position.y > targets[i].transform.position.y + tolerance)
                    {
                        holeIndex = i;
                    }
                }
                do
                {
                    teleportHole = Random.Range(0, targets.Length);
                }
                while (teleportHole != holeIndex);          //Not same hole

            }
            agent.transform.position = targets[teleportHole].transform.position;
            return State.Success;
        //}
        //return State.Running;
    }
}

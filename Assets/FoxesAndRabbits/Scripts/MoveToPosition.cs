using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TheKiwiCoder;
using Unity.VisualScripting;
using UnityEngine.AI;

public class MoveToPosition : ActionNode
{
    public float stoppingDistance = 0.1f;
    public bool updateRotation = true;
    public float acceleration = 40.0f;
    public float tolerance = 1.0f;

    private NavMeshAgent agent;
    private UserInterface UIScript;
    public int FOV = 60;
    public int distanceOfDetection = 60;

    protected override void OnStart() {

        agent = context.gameObject.GetComponent<NavMeshAgent>();
        UIScript = GameObject.FindGameObjectWithTag("UICanvas").GetComponent<UserInterface>();
        //Setting speed to the rabbits speed
        agent.speed = blackboard.rabbitSpeed;

        agent.stoppingDistance = stoppingDistance;
        agent.destination = blackboard.moveToPosition;
        agent.updateRotation = updateRotation;
        agent.acceleration = acceleration;
    }

    protected override void OnStop() {
    }

    protected override State OnUpdate() {
        if (agent.pathPending) {
            return State.Running;
        }

        if (agent.remainingDistance < tolerance) {
            return State.Success;
        }

        if (agent.pathStatus == UnityEngine.AI.NavMeshPathStatus.PathInvalid) {
            return State.Failure;
        }

        //Showing rabbits vision cone
        RaycastHit hit;
        for (int i = 0; i < FOV; i++)
        {
            //Calculating angle of next ray
            Quaternion rotation = Quaternion.AngleAxis((-FOV / 2 + 1 * i), Vector2.up);
            Vector3 rayDir = rotation * agent.transform.forward;

            //Draw ray to screen
            if (UIScript.RabbitWanderGizmosEnabled)
            {
                Debug.DrawRay(agent.transform.position, rayDir * 5, Color.yellow);
            }

            if (Physics.Raycast(agent.transform.position, rayDir, out hit, distanceOfDetection))
            {
                //Draw hit ray to screen in other colour
                if (UIScript.RabbitWanderGizmosEnabled)
                {
                    Debug.DrawRay(agent.transform.position, rayDir * hit.distance, Color.red);
                }

                if(hit.transform.gameObject.tag == "Fox")
                {
                    if (Vector3.Distance(agent.transform.position, hit.transform.position) < 5)
                    {
                        return State.Success;
                    }
                }
            }
        }
        return State.Running;
    }
}

using UnityEngine;
using TheKiwiCoder;
using UnityEngine.AI;

public class SightTarget : ActionNode
{
    private NavMeshAgent agent;
    private UserInterface UIScript;

    public float bestDist = 100;
    private GameObject bestTarget;

    //Editable behaviour tree variables
    public string TargetTag;
    public int FOV = 60;
    public int distanceOfDetection = 60;

    protected override void OnStart() {
        agent = context.gameObject.GetComponent<NavMeshAgent>();
        UIScript = GameObject.FindGameObjectWithTag("UICanvas").GetComponent<UserInterface>();
        bestDist = 100;
        bestTarget = null;
    }

    protected override void OnStop() {
    }

    protected override State OnUpdate()
    {
        //Fire raycast from rabbit in FOV cone
        RaycastHit hit;
        for (int i = 0; i < FOV; i++)
        {
            //Calculating angle of next ray
            Quaternion rotation = Quaternion.AngleAxis((-FOV / 2 + 1 * i), Vector2.up);
            Vector3 rayDir = rotation * agent.transform.forward;

            //Draw ray to screen
            if (UIScript.RabbitDetectionGizmosEnabled)
            {
                Debug.DrawRay(agent.transform.position, rayDir * 5, Color.yellow);
            }

            if (Physics.Raycast(agent.transform.position, rayDir, out hit, distanceOfDetection))
            {
                //Draw hit ray to screen in other colour
                if (UIScript.RabbitDetectionGizmosEnabled)
                {
                    Debug.DrawRay(agent.transform.position, rayDir * hit.distance, Color.red);
                }

                //Calculate to distance to object hit
                float dist = Vector3.Distance(agent.transform.position, hit.transform.position);
                if (dist > distanceOfDetection)
                {
                    return State.Failure;
                }
                if (dist < bestDist)
                {
                    if(hit.transform.gameObject.tag == TargetTag)   //Checks if the object hit is the correct type of object
                    {
                        bestDist = dist;
                        bestTarget = hit.transform.gameObject;
                    }
                }
            }
        }

        //Using closest hit object
        if (bestTarget != null)
        {
            //If object is a fox then set it as the closest visable fox
            if (bestTarget.tag == "Fox")
            {
                blackboard.closestFox = bestTarget;
                return State.Success;
            }
            else    //Move toward object and run until there
            {
                agent.SetDestination(bestTarget.transform.position);
                blackboard.targetObject = bestTarget;
                if (!agent.pathPending && agent.remainingDistance <= agent.stoppingDistance)
                {
                    blackboard.targetObject = bestTarget;
                    return State.Success;
                }
                return State.Running;
            }
        }
        return State.Failure;
    }
}

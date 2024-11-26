using UnityEngine;
using TheKiwiCoder;
using UnityEngine.AI;

public class Hide : ActionNode
{
    private NavMeshAgent agent;

    //Variables for switching holes
    private int teleportHole;

    protected override void OnStart() {
        agent = context.gameObject.GetComponent<NavMeshAgent>();
    }

    protected override void OnStop() {

    }

    protected override State OnUpdate()
    {
        //Finds holes and selects a random hole to teleport to
        GameObject[] targets = GameObject.FindGameObjectsWithTag("RabbitHole");
        if (targets != null)
        {
            teleportHole = Random.Range(0, targets.Length - 1);
        }
        agent.transform.position = targets[teleportHole].transform.position;
        return State.Success;

    }
}

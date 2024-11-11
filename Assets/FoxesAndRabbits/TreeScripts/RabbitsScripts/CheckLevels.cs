using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TheKiwiCoder;
using System.Timers;
using UnityEngine.AI;

public class CheckLevels : ActionNode
{
    private NavMeshAgent agent;
    protected override void OnStart() {
        agent = context.gameObject.GetComponent<NavMeshAgent>();

        if (blackboard.hungryCounter >= 10)
        {
            blackboard.hungry = true;
        }
        if (blackboard.repoduceCounter >= 50)
        {
            blackboard.repoduce = true;
        }
        if (blackboard.tiredCounter >= 30)
        {
            blackboard.tired = true;
        }

        blackboard.rabbitSpeed = 3;
        agent.speed = blackboard.rabbitSpeed;
    }

    protected override void OnStop() {
    }

    protected override State OnUpdate() {
        blackboard.hungryCounter += 1;
        blackboard.repoduceCounter += 1;
        blackboard.tiredCounter += 1;
        return State.Success;
    }
}

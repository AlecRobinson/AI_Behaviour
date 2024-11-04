using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TheKiwiCoder;

public class DeathHunger : ActionNode
{
    protected override void OnStart() {
    }

    protected override void OnStop() {
    }

    protected override State OnUpdate() {
        if (blackboard.hungry == true)
        {
            if(blackboard.hungryCounter > 15)
            {
                Destroy(context.agent.gameObject);
            }
        }
        return State.Success;
    }
}

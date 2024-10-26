using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TheKiwiCoder;

public class Eat : ActionNode
{
    protected override void OnStart() {
        blackboard.hungry = false;
        blackboard.hungryCounter = 0;
    }

    protected override void OnStop() {
    }

    protected override State OnUpdate() {

        Debug.Log(context.agent + "Eaten");
        return State.Success;
    }
}

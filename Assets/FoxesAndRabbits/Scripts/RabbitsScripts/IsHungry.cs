using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TheKiwiCoder;

public class IsHungry : ActionNode
{
    protected override void OnStart() {
    }

    protected override void OnStop() {
    }

    protected override State OnUpdate() {
        //Checks if rabbit is hungry
        if (blackboard.hungry == true)
        {
            return State.Success;
        }
        return State.Failure;
    }
}

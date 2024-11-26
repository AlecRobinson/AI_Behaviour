using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TheKiwiCoder;

public class CanRepoduce : ActionNode
{
    protected override void OnStart() {
    }

    protected override void OnStop() {
    }

    protected override State OnUpdate() {
        //Checks if rabbit is ready to repoduce
        if (blackboard.repoduce == true)
        {
            return State.Success;
        }
        return State.Failure;
    }
}

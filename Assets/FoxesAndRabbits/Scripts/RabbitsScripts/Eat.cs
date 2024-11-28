using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TheKiwiCoder;
using UnityEngine.AI;

public class Eat : ActionNode
{
    protected override void OnStart() {

    }

    protected override void OnStop() {
    }

    protected override State OnUpdate()
    {
        //Getting the target bush
        var bush = blackboard.targetObject;
        if (bush != null)
        {
            //Checking the bush has correct script
            if (bush.TryGetComponent<RegrowBerries>(out RegrowBerries script))
            {
                //Checking if there are berries
                if (script.isBerries != false)
                {
                    //Eating berries on bush
                    script.isBerries = false;
                    script.countdownTime = 5;

                    blackboard.hungry = false;
                    blackboard.hungryCounter = 0;

                    Debug.Log(context.agent + "Eaten");
                    return State.Success;
                }
            }
            Debug.Log("No berries on bush");
            return State.Failure;
        }
        Debug.Log("No bush found");
        return State.Failure;
    }
}

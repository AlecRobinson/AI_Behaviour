using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TheKiwiCoder;
using System.Timers;
using UnityEngine.AI;
using TMPro;

public class CheckLevels : ActionNode
{
    private NavMeshAgent agent;
    public TextMeshProUGUI deathLog;

    protected override void OnStart() {
        agent = context.gameObject.GetComponent<NavMeshAgent>();
        GameObject gameUIPanel = GameObject.FindGameObjectWithTag("GameUIPanel");
        deathLog = gameUIPanel.transform.GetChild(0).GetComponent<TextMeshProUGUI>();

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

        //Catch to stop rabbits living forever if being constantly chased but not caught.
        if (blackboard.hungryCounter > 10000 || blackboard.repoduceCounter > 10000 || blackboard.tiredCounter > 10000)
        {
            deathLog.text += context.agent.name + " perished\n";
            Destroy(context.agent.gameObject);
            return State.Success;
        }

        return State.Success;
    }
}

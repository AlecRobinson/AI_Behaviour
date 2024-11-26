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

        Debug.Log("Gender: " + blackboard.rabbitGender);

        //Checks if the values of the counters equal the genes and toggling the bools
        if (blackboard.hungryCounter >= blackboard.hungryGene)
        {
            blackboard.hungry = true;
        }
        if (blackboard.repoduceCounter >= blackboard.repoduceGene)
        {
            blackboard.repoduce = true;
        }
        if (blackboard.tiredCounter >= blackboard.tiredGene)
        {
            blackboard.tired = true;
        }
        agent.speed = blackboard.rabbitSpeed;
    }

    protected override void OnStop() {
    }

    protected override State OnUpdate() {
        //Incrementing the counters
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

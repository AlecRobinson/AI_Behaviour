using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TheKiwiCoder;
using TMPro;
using UnityEngine.AI;

public class DeathHunger : ActionNode
{
    private NavMeshAgent agent;
    public TextMeshProUGUI deathLog;
    public SpawningStart spawningScript;

    protected override void OnStart() {
        agent = context.gameObject.GetComponent<NavMeshAgent>();
        GameObject gameUIPanel = GameObject.FindGameObjectWithTag("GameUIPanel");
        deathLog = gameUIPanel.transform.GetChild(0).GetComponent<TextMeshProUGUI>();
        spawningScript = GameObject.FindWithTag("Floor").GetComponent<SpawningStart>();
    }

    protected override void OnStop() {
    }

    protected override State OnUpdate() {
        if (blackboard.hungry == true)
        {
            if(blackboard.hungryCounter > blackboard.hungryGene + 30)
            {
                deathLog.text = context.agent.name + " perished of hunger";
                spawningScript.rabbits.Remove(agent.gameObject);
                Destroy(context.agent.gameObject);
                return State.Success;
            }
        }
        return State.Failure;
    }
}

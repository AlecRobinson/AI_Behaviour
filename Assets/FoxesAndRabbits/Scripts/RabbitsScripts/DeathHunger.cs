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
        //Finding the deathLog and spawningScript
        agent = context.gameObject.GetComponent<NavMeshAgent>();
        GameObject gameUIPanel = GameObject.FindGameObjectWithTag("GameUIPanel");
        deathLog = gameUIPanel.transform.GetChild(0).GetComponent<TextMeshProUGUI>();
        spawningScript = GameObject.FindWithTag("Floor").GetComponent<SpawningStart>();
    }

    protected override void OnStop() {
    }

    protected override State OnUpdate() {
        //Checking if the rabbit is hungry
        if (blackboard.hungry == true)
        {
            //Checking if the rabbit is starving
            if(blackboard.hungryCounter > blackboard.hungryGene + 15)
            {
                //Killing rabbit and showing death on UI
                deathLog.text = "Rabbit " + context.agent.name + " perished of hunger";
                Instantiate(spawningScript.deathParticals, agent.transform.position, new Quaternion(0,0,0,0));
                spawningScript.rabbits.Remove(agent.gameObject);
                Destroy(context.agent.gameObject);
                return State.Success;
            }
        }
        return State.Failure;
    }
}

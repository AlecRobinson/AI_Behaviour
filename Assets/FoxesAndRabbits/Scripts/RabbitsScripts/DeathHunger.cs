using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TheKiwiCoder;
using TMPro;

public class DeathHunger : ActionNode
{
    public TextMeshProUGUI deathLog;

    protected override void OnStart() {
        GameObject gameUIPanel = GameObject.FindGameObjectWithTag("GameUIPanel");
        deathLog = gameUIPanel.transform.GetChild(0).GetComponent<TextMeshProUGUI>();
    }

    protected override void OnStop() {
    }

    protected override State OnUpdate() {
        if (blackboard.hungry == true)
        {
            if(blackboard.hungryCounter > 15)
            {
                deathLog.text += context.agent.name + " perished of hunger\n";
                Destroy(context.agent.gameObject);
                return State.Success;
            }
        }
        return State.Failure;
    }
}

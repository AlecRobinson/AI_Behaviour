using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.AI;

//Action to make fox wander
public class HungerDeath : UtilityAction
{
    public SpawningStart spawningScript;
    public TextMeshProUGUI deathLog;

    public override bool CanExecute(NavMeshAgent agent)
    {
        if(agent.GetComponent<FoxUtilityRunner>().hungryness >= 50)
        {
            ActionName = "Dead";
            GameObject gameUIPanel = GameObject.FindGameObjectWithTag("GameUIPanel");
            deathLog = gameUIPanel.transform.GetChild(0).GetComponent<TextMeshProUGUI>();
            spawningScript = GameObject.FindWithTag("Floor").GetComponent<SpawningStart>();
            return true;
        }
       return false;
    }

    public override float EvaluateDiscontempment(NavMeshAgent agent)
    {
        //Calculate discontempment with this actions values
        //There is no discontempment for dying as it will occur naturaly
        float discontempment = 0f;
        return discontempment;
    }

    public override void Run(NavMeshAgent agent)
    {
        deathLog.text = "Fox " + agent.name + " perished of hunger";
        spawningScript.foxes.Remove(agent.gameObject);
        GameObject.Destroy(agent.gameObject);
    }
    public override void UpdateAction(NavMeshAgent agent)
    {
        
    }
    public override void Stop(NavMeshAgent agent)
    {

    }
}

using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

//Action to make fox wander
public class Wander : UtilityAction
{

    public override bool CanExecute(NavMeshAgent agent)
    {
        //Can always wander if its best option
        ActionName = "Wander";
        return true;
    }

    public override float EvaluateDiscontempment(NavMeshAgent agent)
    {
        //Calculate discontempment with this actions values
        float discontempment = 0f;
        FoxUtilityRunner foxValues = agent.GetComponent<FoxUtilityRunner>();
        discontempment = (Mathf.Pow(foxValues.tiredness + 4, 2) + Mathf.Pow(foxValues.hungryness + 3, 2) + Mathf.Pow(foxValues.repoduce + 5, 2));
        if (discontempment < 0)
        {
            discontempment = 0;
        }
        return discontempment;
    }

    public override void Run(NavMeshAgent agent)
    {
        //Find a random value within a radius and move torwards it
        Vector3 maxVal = agent.transform.position + (Vector3.one * 30);
        Vector3 minVal = agent.transform.position + Vector3.one * -30;
        agent.SetDestination(new Vector3(Random.Range(minVal.x, maxVal.z), 0, Random.Range(minVal.x, maxVal.z)));
        agent.GetComponent<FoxUtilityRunner>().tiredness += 4;
        agent.GetComponent<FoxUtilityRunner>().hungryness += 3;
        agent.GetComponent<FoxUtilityRunner>().repoduce += 3;
        IsExecuting = true;
    }
    public override void UpdateAction(NavMeshAgent agent)
    {
        //Stop wandering when its arrived at destination
        if (agent.remainingDistance < 0.1f)
        {
            IsExecuting = false;
        }
    }
    public override void Stop(NavMeshAgent agent)
    {
        
    }
}

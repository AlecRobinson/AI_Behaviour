using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

//Action to make fox wander
public class Wander : UtilityAction
{
    private FoxUtilityRunner foxValues;

    public override bool CanExecute(NavMeshAgent agent)
    {
        //Can always wander if its best option
        ActionName = "Wander";
        foxValues  = agent.GetComponent<FoxUtilityRunner>();
        return true;
    }

    public override float EvaluateDiscontempment(NavMeshAgent agent)
    {
        //Calculate discontempment with this actions values
        float discontempment = 0f;

        discontempment = (Mathf.Pow(foxValues.CheckIfValueBelowZeroDis(foxValues.tiredness + 1), 2) + Mathf.Pow(foxValues.CheckIfValueBelowZeroDis(foxValues.hungryness + 1), 2)); //+ Mathf.Pow(foxValues.CheckIfValueBelowZeroDis(foxValues.repoduce + 1), 2));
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
        foxValues.tiredness += foxValues.CheckIfValueBelowZeroUpdate(foxValues.tiredness, 1);
        foxValues.hungryness += foxValues.CheckIfValueBelowZeroUpdate(foxValues.hungryness, 1);
        foxValues.repoduce += foxValues.CheckIfValueBelowZeroUpdate(foxValues.repoduce, 1);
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
        IsExecuting = false;
    }
}

using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

//Action to make fox wander
public class Sleep : UtilityAction
{
    public float sleepLength = 0.1f;
    public float sleepTimer;
    private FoxUtilityRunner foxValues;

    public override bool CanExecute(NavMeshAgent agent)
    {
        //Can always sleep if its best option
        ActionName = "Sleep";
        foxValues = agent.GetComponent<FoxUtilityRunner>();
        return true;
    }

    public override float EvaluateDiscontempment(NavMeshAgent agent)
    {
        //Calculate discontempment with this actions values
        float discontempment = 0f;
        discontempment = (Mathf.Pow(foxValues.CheckIfValueBelowZeroDis(foxValues.tiredness - 5), 2) 
            + Mathf.Pow(foxValues.CheckIfValueBelowZeroDis(foxValues.hungryness + 3), 2) 
            + Mathf.Pow(foxValues.CheckIfValueBelowZeroDis(foxValues.repoduce + 1), 2));

        if(discontempment < 0)
        {
            discontempment = 0;
        }
        return discontempment;
    }

    public override void Run(NavMeshAgent agent)
    {
        //Set values for after its slept
        agent.SetDestination(agent.transform.position);
        IsExecuting = true;
    
    }
    public override void UpdateAction(NavMeshAgent agent)
    {
        //Sleep for selected time
        sleepTimer -= Time.deltaTime;
        if (sleepTimer <= 0)
        {
            foxValues.tiredness += foxValues.CheckIfValueBelowZeroUpdate(foxValues.tiredness, -5);
            foxValues.hungryness += foxValues.CheckIfValueBelowZeroUpdate(foxValues.hungryness, 3);
            foxValues.repoduce += foxValues.CheckIfValueBelowZeroUpdate(foxValues.repoduce, 1);
            sleepTimer = sleepLength;
            IsExecuting = false;
        }
    }
    public override void Stop(NavMeshAgent agent)
    {
        IsExecuting = false;
    }
}

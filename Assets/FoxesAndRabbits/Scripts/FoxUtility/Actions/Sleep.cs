using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

//Action to make fox wander
public class Sleep : UtilityAction
{
    public float sleepLength = 2;
    public float sleepTimer;

    public override bool CanExecute(NavMeshAgent agent)
    {
        //Can always sleep if its best option
        ActionName = "Sleep";
        return true;
    }

    public override float EvaluateDiscontempment(NavMeshAgent agent)
    {
        //Calculate discontempment with this actions values
        float discontempment = 0f;
        FoxUtilityRunner foxValues = agent.GetComponent<FoxUtilityRunner>();
        discontempment = (Mathf.Pow(foxValues.tiredness - 10, 2) + Mathf.Pow(foxValues.hungryness + 3, 2));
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
        Debug.Log("Start Sleeping");
        IsExecuting = true;
    
    }
    public override void UpdateAction(NavMeshAgent agent)
    {
        //Sleep for selected time
        sleepTimer -= Time.deltaTime;
        if (sleepTimer <= 0)
        {
            agent.GetComponent<FoxUtilityRunner>().tiredness -= 10;               //Correct this its wrong
            agent.GetComponent<FoxUtilityRunner>().hungryness += 3;
            sleepTimer = sleepLength;
            IsExecuting = false;
            Debug.Log("Stop Sleeping");
        }
    }
    public override void Stop(NavMeshAgent agent)
    {

    }
}

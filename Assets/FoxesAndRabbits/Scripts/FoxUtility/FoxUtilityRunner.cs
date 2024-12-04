using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEditor.Playables;
using UnityEngine;
using UnityEngine.AI;

public class FoxUtilityRunner : MonoBehaviour
{
    private NavMeshAgent agent;
    //Stops AI from make decision every frame to reduce processing power.
    public float decisionTime = 1f;
    public float decisionTimer;

    //Action variables
    public List<UtilityAction> actions = new List<UtilityAction>();
    public UtilityAction currentAction = new Wander();
    public string actionName;

    //Foxes individual values
    public float UIdiscontempment;
    public int tiredness;
    public int hungryness;
    public int repoduce;

    void Start()
    {
        agent = gameObject.GetComponent<NavMeshAgent>();

        //Add all actions to list
        actions.Add(new Wander());
        actions.Add(new Sleep());
        actions.Add(new Chase());
        actions.Add(new FoxRepoduce());
        actions.Add(new HungerDeath());

        //Randomising foxes starting values
        tiredness = Random.Range(1, 11);
        hungryness = Random.Range(1, 16);
        repoduce = Random.Range(1, 21);
    }


    void Update()
    {
        //Checking if a decision should be made
        decisionTimer -= Time.deltaTime;
        if (decisionTimer <= 0)
        {
            decisionTimer = decisionTime;
            ChooseAction();
        }

        //Checking if actions are currently being executed and updating them
        foreach (UtilityAction action in actions)
        {
            if (action.IsExecuting)
            {
                action.UpdateAction(agent);
                break;
            }
        }
    }

    //Using action discontempment and fox values. Choose the best action
    private void ChooseAction()
    {
        UtilityAction bestActionChoice = null;
        float lowestDiscontempment = float.MaxValue;

        foreach (UtilityAction action in actions)
        {
            if (action.CanExecute(agent))   //Checking if action can run first to reduce extra unnecessary checks
            {
                float discontempment = action.EvaluateDiscontempment(agent);        //Calulate the discontemptment for all availible actions
                if (discontempment < lowestDiscontempment)
                {
                    lowestDiscontempment = discontempment;
                    UIdiscontempment = lowestDiscontempment;
                    bestActionChoice = action;
                }
            }
        }

        if (bestActionChoice != null)
        {
            if (currentAction.IsExecuting)          //Checking if the current action is still running 
            {
                float discontempment = currentAction.EvaluateDiscontempment(agent);     //Calcualting if the current action is still the best one 
                if (discontempment <= lowestDiscontempment)
                {
                    //Debug.Log("No change" + currentAction.ActionName);
                    return;
                }
                currentAction.Stop(agent);
                //Debug.Log("Stop" + currentAction.ActionName);
            }
            currentAction = bestActionChoice;
            actionName = bestActionChoice.ActionName;   //Set action name for UI uses
            bestActionChoice.Run(agent);
            //Debug.Log("Restarted" + currentAction.ActionName);
        }
    }

    //Used by all actions discontempment to see if values are below zero. 
    public int CheckIfValueBelowZeroDis(int value)
    {
        if(value < 0)
        {
            return 0;
        }
        return value;
    }
    public int CheckIfValueBelowZeroUpdate(int value, int addition)
    {
        if (value + addition < 0)
        {
            return 0;
        }
        return addition;
    }
}

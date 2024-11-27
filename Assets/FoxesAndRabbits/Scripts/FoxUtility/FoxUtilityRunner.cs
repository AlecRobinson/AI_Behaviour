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
    public float decisionTime;
    public float decisionTimer;

    //Action variables
    public List<UtilityAction> actions = new List<UtilityAction>();
    public UtilityAction currentAction = new Wander();
    public string actionName;

    //Foxes individual values
    public int tiredness = 10;
    public int hungryness = 10;
    public int repoduce = 20;

    void Start()
    {
        agent = gameObject.GetComponent<NavMeshAgent>();

        //Add all actions to list
        actions.Add(new Wander());
        actions.Add(new Sleep());
        actions.Add(new Chase());
        actions.Add(new FoxRepoduce());
        actions.Add(new HungerDeath());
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

        //Checking if and actions are currently being executed and updating them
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
                    bestActionChoice = action;
                }
            }
        }
        if (bestActionChoice != null)
        {
            if (currentAction.IsExecuting)          //Checking if the current action is still running 
            {
                float discontempment = currentAction.EvaluateDiscontempment(agent);     //Calcualting if the current action is still the best one 
                if (discontempment < lowestDiscontempment)
                {
                    lowestDiscontempment = discontempment;
                    bestActionChoice = currentAction;
                }
                //else                            //If its not then stop action select new best action and start run that
                //{
                //    currentAction.IsExecuting = false;
                //    currentAction = bestActionChoice;
                //    bestActionChoice.Run(agent);
                //}
            }
            else                        //If its not then stop action select new best action and start run that
            {
                currentAction.IsExecuting = false;
                currentAction = bestActionChoice;
                bestActionChoice.Run(agent);
            }
            actionName = bestActionChoice.ActionName;   //Set action name for UI uses
        }
    }
}

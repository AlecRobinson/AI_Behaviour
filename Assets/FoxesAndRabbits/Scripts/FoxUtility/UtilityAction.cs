using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

//Base class for all actions to inherit from
public abstract class UtilityAction
{
    public bool IsExecuting { get; set; }     //bool for is action currently running
    public string ActionName { get; set; }      //Name for action to use in debugs and UI

    public abstract bool CanExecute(NavMeshAgent agent);  //Checks the values to see if action can be executed
    public abstract float EvaluateDiscontempment(NavMeshAgent agent); //Finds the discontempment
    public abstract void Run(NavMeshAgent agent); //Starts action
    public abstract void UpdateAction(NavMeshAgent agent);    //Updates the action if it isnt complete
    public abstract void Stop(NavMeshAgent agent);      //Runs to end the action before starting the next
}

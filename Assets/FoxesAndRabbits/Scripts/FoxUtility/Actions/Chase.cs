using System.Collections;
using System.Collections.Generic;
using TheKiwiCoder;
using Unity.VisualScripting;
using UnityEditor;
using UnityEditor.Experimental.GraphView;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.UIElements;

//Action to make fox wander
public class Chase : UtilityAction
{
    public SpawningStart spawningScript;
    private FoxSight foxSightScript;
    private FoxUtilityRunner foxValues;

    public override bool CanExecute(NavMeshAgent agent)
    {
        //Only able to execute if it sees a rabbit
        ActionName = "Chase";
        foxValues = agent.GetComponent<FoxUtilityRunner>();
        spawningScript = GameObject.FindWithTag("Floor").GetComponent<SpawningStart>();
        foxSightScript = agent.GetComponentInChildren<FoxSight>();
        if (foxSightScript.bestRabbit != null)
        {
            return true;
        }
        return false;
    }

    public override float EvaluateDiscontempment(NavMeshAgent agent)
    {
        //Calculate discontempment with this actions values
        float discontempment = 0f;
        discontempment = Mathf.Pow(foxValues.CheckIfValueBelowZeroDis(foxValues.tiredness + 6), 2)
            + Mathf.Pow(foxValues.CheckIfValueBelowZeroDis(foxValues.hungryness - 15), 2)
            + Mathf.Pow(foxValues.CheckIfValueBelowZeroDis(foxValues.repoduce + 1), 2);

        if (discontempment < 0)
        {
            discontempment = 0;
        }
        return discontempment;
    }

    public override void Run(NavMeshAgent agent)
    {
        //Finds closest rabbit and sets its destination path
        GameObject bestRabbit = foxSightScript.bestRabbit;
        if (bestRabbit != null)
        {
            //Debug.DrawLine(agent.transform.position, bestRabbit.transform.position, Color.blue, 2);
            agent.SetDestination(bestRabbit.transform.position);
            agent.speed = 6f;           //Making fox run faster to catch rabbit
            IsExecuting = true;
            Debug.Log("StartedChasing");
        }
    }
    public override void UpdateAction(NavMeshAgent agent)
    {
        //While action is being run.
        //Finds closest rabbit and sets its destination path checks whether rabbit is close enough to eat
        GameObject bestRabbit = foxSightScript.bestRabbit;
        if (bestRabbit != null)
        {
            agent.SetDestination(bestRabbit.transform.position);
            Collider[] rabbitsFound = agent.GetComponentInChildren<FoxEat>().rabbitsFound.ToArray();
            if (rabbitsFound.Length != 0)
            {
                if (!bestRabbit.gameObject.transform.parent.TryGetComponent<GeneratingGenes>(out GeneratingGenes script))   //Checking if rabbit is still generating
                {
                    agent.GetComponentInChildren<FoxEat>().rabbitsFound.Clear();
                    GameObject.Instantiate(spawningScript.deathParticals, agent.transform.position, new Quaternion(0, 0, 0, 0));
                    UnityEngine.Object.Destroy(bestRabbit.gameObject);
                    foxValues.tiredness += foxValues.CheckIfValueBelowZeroUpdate(foxValues.tiredness, 6);
                    foxValues.hungryness += foxValues.CheckIfValueBelowZeroUpdate(foxValues.hungryness, -15);
                    foxValues.repoduce += foxValues.CheckIfValueBelowZeroUpdate(foxValues.repoduce, 1);
                    agent.speed = 3f;           //Making fox slow down after catching a rabbit
                    Debug.Log("Fox Eaten");
                    IsExecuting = false;
                }
            }
        }
    }
    public override void Stop(NavMeshAgent agent)
    {
        IsExecuting = false;
    }
}

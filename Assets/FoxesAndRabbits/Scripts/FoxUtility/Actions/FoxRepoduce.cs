using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.WSA;

public class FoxRepoduce : UtilityAction
{
    public SpawningStart spawningScript;
    private FoxEat foxCloseScript;
    private GameObject foxDen;

    public override bool CanExecute(NavMeshAgent agent)
    {
        //Can always wander if its best option
        ActionName = "Repoduce";
        spawningScript = GameObject.FindWithTag("Floor").GetComponent<SpawningStart>();
        foxCloseScript = agent.GetComponentInChildren<FoxEat>();
        if (spawningScript.foxes.Count <= 6)
        {
            if (agent.GetComponent<FoxUtilityRunner>().repoduce >= 40)
            {
                foxDen = spawningScript.foxDen;
                return true;
            }
        }
        return false;
    }

    public override float EvaluateDiscontempment(NavMeshAgent agent)
    {
        //Calculate discontempment with this actions values
        float discontempment = 0f;
        FoxUtilityRunner foxValues = agent.GetComponent<FoxUtilityRunner>();
        discontempment = Mathf.Pow(foxValues.tiredness + 3, 2) + Mathf.Pow(foxValues.hungryness + 2, 2);
        if (discontempment < 0)
        {
            discontempment = 0;
        }
        return discontempment;
    }

    public override void Run(NavMeshAgent agent)
    {
        //Finds closest fox and sets its destination path
        
        if (foxDen != null)
        {
            agent.SetDestination(foxDen.transform.position);
            IsExecuting = true;
            agent.GetComponent<FoxUtilityRunner>().tiredness += 5;
        }
    }
    public override void UpdateAction(NavMeshAgent agent)
    {
        agent.SetDestination(foxDen.transform.position);
        //Stop when its arrived at destination
        if (!agent.pathPending)
        {
            if (agent.remainingDistance < 0.1f)
            {
                if (foxCloseScript.foxFound != null)
                {
                    //CreateNewFox(agent);
                    agent.GetComponent<FoxUtilityRunner>().hungryness += 2;
                    agent.GetComponent<FoxUtilityRunner>().repoduce = 0;
                    IsExecuting = false;
                }
            }
        }
    }
    public override void Stop(NavMeshAgent agent)
    {

    }

    public void CreateNewFox(NavMeshAgent agent)
    {
        var newFoxPos = new Vector3(agent.transform.position.x + 1, 0, agent.transform.position.z + 1);
        GameObject newFox = GameObject.Instantiate(spawningScript.foxPrefab, newFoxPos, Quaternion.identity, agent.transform.parent);
        newFox.transform.name = spawningScript.foxNames[Random.Range(0, spawningScript.foxNames.Length)] + " " + spawningScript.foxes.Count;         //Naming the foxes with a name and random number to differeniate between other foxes
        spawningScript.foxes.Add(newFox);

        Debug.Log(agent + "Baby!!!!");
    }
}

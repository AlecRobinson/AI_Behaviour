using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

public class FoxRepoduce : UtilityAction
{
    public SpawningStart spawningScript;

    public override bool CanExecute(NavMeshAgent agent)
    {
        //Can always wander if its best option
        ActionName = "Repoduce";
        spawningScript = GameObject.FindWithTag("Floor").GetComponent<SpawningStart>();
        if (spawningScript.foxes.Count <= 6)
        {
            if (agent.GetComponent<FoxUtilityRunner>().repoduce >= 20)
            {
                return true;
            }
        }
        return false;
    }

    public override float EvaluateDiscontempment(NavMeshAgent agent)
    {
        //Calculate discontempment with this actions values
        float discontempment = 0f;

        discontempment = (Mathf.Pow(agent.GetComponent<FoxUtilityRunner>().tiredness + 5, 2) + Mathf.Pow(agent.GetComponent<FoxUtilityRunner>().hungryness + 2, 2));
        if (discontempment < 0)
        {
            discontempment = 0;
        }
        return discontempment;
    }

    public override void Run(NavMeshAgent agent)
    {
        //Finds closest fox and sets its destination path
        Collider bestFox = FindBestFox(agent);
        if (bestFox != null)
        {
            agent.SetDestination(bestFox.transform.position);
            IsExecuting = true;
            agent.GetComponent<FoxUtilityRunner>().tiredness += 5;
        }
    }
    public override void UpdateAction(NavMeshAgent agent)
    {
        //Stop wandering when its arrived at destination
        if (agent.remainingDistance < 0.1f)
        {
            CreateNewFox(agent);
            agent.GetComponent<FoxUtilityRunner>().hungryness += 2;
            agent.GetComponent<FoxUtilityRunner>().repoduce = 0;
            IsExecuting = false;
        }
    }

    public void CreateNewFox(NavMeshAgent agent)
    {
        var newFoxPos = new Vector3(agent.transform.position.x + 1, 0, agent.transform.position.z + 1);
        GameObject newFox = GameObject.Instantiate(spawningScript.foxPrefab, newFoxPos, Quaternion.identity, agent.transform.parent);
        newFox.transform.name = spawningScript.foxNames[Random.Range(0, spawningScript.foxNames.Length)] + " " + spawningScript.foxes.Count;         //Naming the foxes with a name and random number to differeniate between other foxes
        spawningScript.foxes.Add(newFox);

        Debug.Log(agent + "Baby!!!!");
    }

    public Collider FindBestFox(NavMeshAgent agent)
    {
        //Using the distance between found rabbits and fox, find closest rabbit to chase.
        float bestDist = float.MaxValue;
        Collider bestFox = null;
        Collider[] foxFound = agent.GetComponentInChildren<FoxSight>().foxFound.ToArray();
        if (foxFound.Length != 0)
        {
            for (int i = 0; i < foxFound.Length; i++)
            {
                if (foxFound[i] != null)
                {
                    float dist = Vector3.Distance(agent.transform.position, foxFound[i].transform.position);
                    if (dist < bestDist)
                    {
                        bestDist = dist;
                        bestFox = foxFound[i];
                    }
                }
            }
        }
        return bestFox;
    }
}

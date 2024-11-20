using System.Collections;
using System.Collections.Generic;
using TheKiwiCoder;
using Unity.VisualScripting;
using UnityEditor;
using UnityEngine;
using UnityEngine.AI;
using static UnityEngine.GraphicsBuffer;

//Action to make fox wander
public class Chase : UtilityAction
{

    public override bool CanExecute(NavMeshAgent agent)
    {
        //Only able to execute if it sees a rabbit
        ActionName = "Chase";
        Collider[] rabbitsFound = agent.GetComponentInChildren<FoxSight>().rabbitsFound.ToArray();
        if (rabbitsFound.Length != 0)
        {
            return true;
        }
        return false;
    }

    public override float EvaluateDiscontempment(NavMeshAgent agent)
    {
        //Calculate discontempment with this actions values
        float discontempment = 0f;

        discontempment = (Mathf.Pow(agent.GetComponent<FoxUtilityRunner>().tiredness, 2) + Mathf.Pow(agent.GetComponent<FoxUtilityRunner>().hungryness - 5, 2));
        if (discontempment < 0)
        {
            discontempment = 0;
        }
        return discontempment;
    }

    public override void Run(NavMeshAgent agent)
    {
        //Finds closest rabbit and sets its destination path
        Collider bestRabbit = FindBestRabbit(agent);
        if (bestRabbit != null)
        {
            agent.SetDestination(bestRabbit.transform.position);
            IsExecuting = true;
            Debug.Log("StartedChasing");
            agent.GetComponent<FoxUtilityRunner>().tiredness += 6;
        }
    }
    public override void UpdateAction(NavMeshAgent agent)
    {
        //While action is being run.
        //Finds closest rabbit and sets its destination path checks whether rabbit is close enough to eat
        Collider bestRabbit = FindBestRabbit(agent);
        if (bestRabbit != null)
        {
            Collider[] rabbitsFound = agent.GetComponentInChildren<FoxEat>().rabbitsFound.ToArray();
            if (rabbitsFound.Length != 0)
            {
                if (bestRabbit.gameObject.transform.parent.GetComponent<BehaviourTreeRunner>().tree.blackboard.generatingGenes == false //Issue here
                    || rabbitsFound[0] != null)
                {
                    Debug.Log(agent.GetComponentInChildren<FoxSight>().rabbitsFound.Count);
                    agent.GetComponentInChildren<FoxSight>().rabbitsFound.Clear();
                    Debug.Log(agent.GetComponentInChildren<FoxSight>().rabbitsFound.Count);
                    agent.GetComponentInChildren<FoxEat>().rabbitsFound.Clear();
                    UnityEngine.Object.Destroy(rabbitsFound[0].gameObject);
                    agent.GetComponent<FoxUtilityRunner>().hungryness -= 5;
                    Debug.Log("Fox Eaten");
                    IsExecuting = false;
                }
            }
        }
    }

    public Collider FindBestRabbit(NavMeshAgent agent)
    {
        //Using the distance between found rabbits and fox, find closest rabbit to chase.
        float bestDist = float.MaxValue;
        Collider bestRabbit = null;
        Collider[] rabbitsFound = agent.GetComponentInChildren<FoxSight>().rabbitsFound.ToArray();
        if (rabbitsFound.Length != 0)
        {
            for (int i = 0; i < rabbitsFound.Length; i++)
            {
                if (rabbitsFound[i] != null)
                {
                    float dist = Vector3.Distance(agent.transform.position, rabbitsFound[i].transform.position);
                    if (dist < bestDist)
                    {
                        bestDist = dist;
                        bestRabbit = rabbitsFound[i];
                    }
                }
            }
        }
        return bestRabbit;
    }
}

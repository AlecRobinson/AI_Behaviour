using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TheKiwiCoder;
using UnityEngine.AI;
using Unity.VisualScripting;

public class Repoduce : ActionNode
{
    private NavMeshAgent agent;
    public GameObject otherRabbit;
    public SpawningStart spawningScript;

    protected override void OnStart()
    {
        agent = context.gameObject.GetComponent<NavMeshAgent>();
        spawningScript = GameObject.FindWithTag("Floor").GetComponent<SpawningStart>();
    }

    protected override void OnStop()
    {
    }

    protected override State OnUpdate()
    {
        //Getting the closest rabbit which should be right next to this agent
        var rabbit = blackboard.targetObject;
        if (rabbit != null)
        {
            if (blackboard.rabbitGender != rabbit.gameObject.GetComponent<BehaviourTreeRunner>().tree.blackboard.rabbitGender)   //Opposite gender rabbits to repoduce
            {
                otherRabbit = rabbit;
                agent.AddComponent<GeneratingGenes>();                  //Adding a deualt script to stop foxes from eating the rabbit while its making baby
                otherRabbit.gameObject.AddComponent<GeneratingGenes>();     
                var newRabbitPos = new Vector3(agent.transform.position.x + 1, 0, agent.transform.position.z + 1);
                GameObject newRabbit = Instantiate(spawningScript.rabbitPrefab, newRabbitPos, Quaternion.identity, agent.transform.parent);
                newRabbit.AddComponent<GeneratingGenes>();                  //Adding a deualt script to stop foxes from eating the rabbit while its getting born
                newRabbit.transform.name = spawningScript.rabbitNames[Random.Range(0, spawningScript.rabbitNames.Length)] + " " + spawningScript.rabbits.Count;         //Naming the rabbits with a name and random number to differeniate between other rabbits
                AssignNewGenes(newRabbit);
                ResetingCouters(newRabbit);
                spawningScript.rabbits.Add(newRabbit);      //Adding it to the list of all rabbits
                
                //Removing all the default scripts so foxes can eat again
                Destroy(newRabbit.GetComponent<GeneratingGenes>());
                Destroy(agent.GetComponent<GeneratingGenes>());
                Destroy(otherRabbit.gameObject.GetComponent<GeneratingGenes>());
                //Reseting counters
                blackboard.repoduce = false;
                blackboard.repoduceCounter = 0;

                //Spawning particals
                Instantiate(spawningScript.particals, newRabbit.transform.position, new Quaternion(0, 0, 0, 0));

                Debug.Log(context.agent + "Rabbit Baby!!!!");
                return State.Success;
            }
        }
        return State.Failure;
    }

    //Assigning new genes to rabbit using mutation and inheritance of parents genes
    private void AssignNewGenes(GameObject rabbit)
    {
        var otherBlackboard = otherRabbit.gameObject.GetComponent<BehaviourTreeRunner>().tree.blackboard;
        var newBlackboard = rabbit.gameObject.GetComponent<BehaviourTreeRunner>().tree.blackboard;
        int randNum = Random.Range(0, 4);

        //Randomising one of its genes to create a random affect
        switch (randNum) 
        { 
            case 0:
                rabbit.gameObject.GetComponent<BehaviourTreeRunner>().tree.blackboard.hungryGene = Random.Range(5, 10);

                //Repoduction
                if (blackboard.repoduceGene > otherBlackboard.repoduceGene)
                {
                    newBlackboard.repoduceGene = blackboard.repoduceGene;
                }
                else
                {
                    newBlackboard.repoduceGene = otherBlackboard.repoduceGene;
                }
                //Tiredness
                if (blackboard.tiredGene > otherBlackboard.tiredGene)
                {
                    newBlackboard.tiredGene = blackboard.tiredGene;
                }
                else
                {
                    newBlackboard.tiredGene = otherBlackboard.tiredGene;
                }
                //Speed
                if (blackboard.rabbitSpeed > otherBlackboard.rabbitSpeed)
                {
                    newBlackboard.rabbitSpeed = blackboard.rabbitSpeed;
                }
                else
                {
                    newBlackboard.rabbitSpeed = otherBlackboard.rabbitSpeed;
                }
                break;
            case 1:
                rabbit.gameObject.GetComponent<BehaviourTreeRunner>().tree.blackboard.repoduceGene = Random.Range(10, 15);

                //Hunger
                if (blackboard.hungryGene > otherBlackboard.hungryGene)
                {
                    newBlackboard.hungryGene = blackboard.hungryGene;
                }
                else
                {
                    newBlackboard.hungryGene = otherBlackboard.hungryGene;
                }
                //Tiredness
                if (blackboard.tiredGene > otherBlackboard.tiredGene)
                {
                    newBlackboard.tiredGene = blackboard.tiredGene;
                }
                else
                {
                    newBlackboard.tiredGene = otherBlackboard.tiredGene;
                }
                //Speed
                if (blackboard.rabbitSpeed > otherBlackboard.rabbitSpeed)
                {
                    newBlackboard.rabbitSpeed = blackboard.rabbitSpeed;
                }
                else
                {
                    newBlackboard.rabbitSpeed = otherBlackboard.rabbitSpeed;
                }
                break;
            case 2:
                rabbit.gameObject.GetComponent<BehaviourTreeRunner>().tree.blackboard.tiredGene = Random.Range(20, 30);
                //Hunger
                if (blackboard.hungryGene > otherBlackboard.hungryGene)
                {
                    newBlackboard.hungryGene = blackboard.hungryGene;
                }
                else
                {
                    newBlackboard.hungryGene = otherBlackboard.hungryGene;
                }
                //Repoduction
                if (blackboard.repoduceGene > otherBlackboard.repoduceGene)
                {
                    newBlackboard.repoduceGene = blackboard.repoduceGene;
                }
                else
                {
                    newBlackboard.repoduceGene = otherBlackboard.repoduceGene;
                }
                //Speed
                if (blackboard.rabbitSpeed > otherBlackboard.rabbitSpeed)
                {
                    newBlackboard.rabbitSpeed = blackboard.rabbitSpeed;
                }
                else
                {
                    newBlackboard.rabbitSpeed = otherBlackboard.rabbitSpeed;
                }
                break;
            case 3:
                rabbit.gameObject.GetComponent<BehaviourTreeRunner>().tree.blackboard.rabbitSpeed = Random.Range(3, 8);
                //Hunger
                if (blackboard.hungryGene > otherBlackboard.hungryGene)
                {
                    newBlackboard.hungryGene = blackboard.hungryGene;
                }
                else
                {
                    newBlackboard.hungryGene = otherBlackboard.hungryGene;
                }
                //Repoduction
                if (blackboard.repoduceGene > otherBlackboard.repoduceGene)
                {
                    newBlackboard.repoduceGene = blackboard.repoduceGene;
                }
                else
                {
                    newBlackboard.repoduceGene = otherBlackboard.repoduceGene;
                }
                //Tiredness
                if (blackboard.tiredGene > otherBlackboard.tiredGene)
                {
                    newBlackboard.tiredGene = blackboard.tiredGene;
                }
                else
                {
                    newBlackboard.tiredGene = otherBlackboard.tiredGene;
                }
                break;
            default:
                break;
        }

        //Gender
        int maleRabbits = 0;
        int femaleRabbits = 0;

        for (int i = 0; i < spawningScript.rabbits.Count; i++)
        {
            if(spawningScript.rabbits[i] != null)
            {
                if (spawningScript.rabbits[i].gameObject.GetComponent<BehaviourTreeRunner>().tree.blackboard.rabbitGender == "Male")
                {
                    maleRabbits++;
                }
                else
                {
                    femaleRabbits++;
                }
            }
        }

        if(maleRabbits > femaleRabbits)
        {
            rabbit.gameObject.GetComponent<BehaviourTreeRunner>().tree.blackboard.rabbitGender = "Female";
        }
        else
        {
            rabbit.gameObject.GetComponent<BehaviourTreeRunner>().tree.blackboard.rabbitGender = "Male";
        }
    }

    //Reseting all counters for new rabbit
    private void ResetingCouters(GameObject rabbit)
    {
        rabbit.gameObject.GetComponent<BehaviourTreeRunner>().tree.blackboard.hungryCounter = 0;
        rabbit.gameObject.GetComponent<BehaviourTreeRunner>().tree.blackboard.repoduceCounter = 0;
        rabbit.gameObject.GetComponent<BehaviourTreeRunner>().tree.blackboard.tiredCounter = 0;
    }
}

using UnityEngine;
using TheKiwiCoder;

public class SetGenes : ActionNode
{
    public SpawningStart spawningScript;

    protected override void OnStart() {
        spawningScript = GameObject.FindWithTag("Floor").GetComponent<SpawningStart>();
    }

    protected override void OnStop() {
    }

    //Check if genes have been assigned if not assign them
    protected override State OnUpdate() {
        if (!spawningScript.AdditionalRabbits)
        {
            if (spawningScript.StartingGenesAssigned == false)
            {
                foreach (var rabbit in spawningScript.rabbits)
                {
                    AssignGenes(rabbit);
                }
                spawningScript.StartingGenesAssigned = true;
                return State.Success;
            }
        }
        else
        {
            if (spawningScript.StartingGenesAssigned == false)
            {
                foreach (var rabbit in spawningScript.AddRabbits)
                {
                    AssignGenes(rabbit);
                }
                spawningScript.StartingGenesAssigned = true;
                spawningScript.AdditionalRabbits = false;
                return State.Success;
            }
        }
        return State.Success;
    }

    //Assinging a rabbit its genes
    public void AssignGenes(GameObject rabbit)
    {
        //Getting the blackboard of rabbit
        var rabbitBlackboard = rabbit.gameObject.GetComponent<BehaviourTreeRunner>().tree.blackboard;
        int randNum = Random.Range(0, 20);
        //If even then male if odd then female
        if (randNum % 2 == 0)
        {
            rabbitBlackboard.rabbitGender = "Male";
        }
        else
        {
            rabbitBlackboard.rabbitGender = "Female";
        }
        Debug.Log("Gender: " + rabbitBlackboard.rabbitGender);

        //Assigning random genes from range to stop large numbers
        rabbitBlackboard.rabbitSpeed = Random.Range(3, 8);
        rabbitBlackboard.hungryGene = Random.Range(5, 10);
        rabbitBlackboard.repoduceGene = Random.Range(10, 15);
        rabbitBlackboard.tiredGene = Random.Range(20, 30);

        //Reseting counter
        rabbitBlackboard.hungryCounter = 0;
        rabbitBlackboard.repoduceCounter = 0;
        rabbitBlackboard.tiredCounter = 0;
    }
}

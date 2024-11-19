using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;
using TheKiwiCoder;

public class SpawningStart : MonoBehaviour
{
    public GameObject spawningFloor;
    public float spawningArea;

    public GameObject rabbitPrefab;
    public GameObject rabbitParentCleaner;
    [SerializeField] public string[] rabbitNames;
    public List<GameObject> rabbits = new List<GameObject>();

    public GameObject foxPrefab;
    public GameObject foxParentCleaner;
    [SerializeField] public string[] foxNames;
    public List<GameObject> foxes = new List<GameObject>();


    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void StartSpawning(int numFox, int numRabbit)
    {
        Debug.Log("Spawning" + numRabbit + numFox);
        spawningArea = spawningFloor.transform.localScale.x * 5;
        for (int i = 0; i < numRabbit; i++)
        {
            var rabbitPos = new Vector3(Random.Range(-spawningArea, spawningArea), 0, Random.Range(-spawningArea, spawningArea));
            GameObject currentRabbit = Instantiate(rabbitPrefab, rabbitPos, Quaternion.identity, rabbitParentCleaner.transform);
            currentRabbit.transform.name = rabbitNames[Random.Range(0, rabbitNames.Length)] + " " + i;         //Naming the rabbits with a name and random number to differeniate between other rabbits
            int randNum = Random.Range(0, 2);
            AssignGenes(currentRabbit, randNum);
            rabbits.Add(currentRabbit);
        }
        for (int i = 0; i < numFox; i++)
        {
            var foxPos = new Vector3(Random.Range(-spawningArea, spawningArea), 0, Random.Range(-spawningArea, spawningArea));
            GameObject foxRabbit = Instantiate(foxPrefab, foxPos, Quaternion.identity, foxParentCleaner.transform);
            foxRabbit.transform.name = foxNames[Random.Range(0, foxNames.Length)] + " " + i;         //Naming the foxes with a name and random number to differeniate between other foxes
            foxes.Add(foxRabbit);
        }
    }

    public void AssignGenes(GameObject rabbit, int randNum)
    {
        if (randNum == 1)
        {
            rabbit.gameObject.GetComponent<BehaviourTreeRunner>().tree.blackboard.rabbitGender = "Male";
        }
        else
        {
            rabbit.gameObject.GetComponent<BehaviourTreeRunner>().tree.blackboard.rabbitGender = "Female";
        }
        
        rabbit.gameObject.GetComponent<BehaviourTreeRunner>().tree.blackboard.rabbitSpeed = Random.Range(3,8);

        rabbit.gameObject.GetComponent<BehaviourTreeRunner>().tree.blackboard.hungryGene = Random.Range(10,20);
        rabbit.gameObject.GetComponent<BehaviourTreeRunner>().tree.blackboard.repoduceGene = Random.Range(20, 30);
        rabbit.gameObject.GetComponent<BehaviourTreeRunner>().tree.blackboard.tiredGene = Random.Range(30, 50);
    }
}

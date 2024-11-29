using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;
using TheKiwiCoder;
using UnityEditor.Experimental.GraphView;

public class SpawningStart : MonoBehaviour
{
    public GameObject spawningFloor;
    public float spawningArea;

    //Rabbit variables
    public GameObject rabbitPrefab;
    public GameObject rabbitParentCleaner;
    [SerializeField] public string[] rabbitNames;
    public List<GameObject> rabbits = new List<GameObject>();
    public bool StartingGenesAssigned;


    //Fox variables
    public GameObject foxPrefab;
    public GameObject foxParentCleaner;
    [SerializeField] public string[] foxNames;
    public List<GameObject> foxes = new List<GameObject>();
    public GameObject foxDen;

    //Particals
    public GameObject particals;
    public GameObject deathParticals;

    public void StartSpawning(int numFox, int numRabbit)
    {
        Debug.Log("Spawning - Rabbits: " + numRabbit + " Foxes: " + numFox);
        spawningArea = spawningFloor.transform.localScale.x * 5;

        for (int i = 0; i < numRabbit; i++)
        {
            var rabbitPos = new Vector3(Random.Range(-spawningArea, spawningArea), 0, Random.Range(-spawningArea, spawningArea));
            GameObject currentRabbit = Instantiate(rabbitPrefab, rabbitPos, Quaternion.identity, rabbitParentCleaner.transform);
            currentRabbit.transform.name = rabbitNames[Random.Range(0, rabbitNames.Length)] + " " + i;         //Naming the rabbits with a name and random number to differeniate between other rabbits
            rabbits.Add(currentRabbit);
        }

        for (int i = 0; i < numFox; i++)
        {
            var foxPos = new Vector3(Random.Range(-spawningArea, spawningArea), 0, Random.Range(-spawningArea, spawningArea));
            GameObject currentFox = Instantiate(foxPrefab, foxPos, Quaternion.identity, foxParentCleaner.transform);
            currentFox.transform.name = foxNames[Random.Range(0, foxNames.Length)] + " " + i;         //Naming the foxes with a name and random number to differeniate between other foxes
            foxes.Add(currentFox);
        }

        StartingGenesAssigned = false;
    }
}

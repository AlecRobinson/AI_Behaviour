using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SpawningStart : MonoBehaviour
{
    public GameObject spawningFloor;
    public float spawningArea;

    public GameObject rabbitPrefab;
    public GameObject rabbitParentCleaner;
    [SerializeField] public string[] rabbitNames;
    public List<GameObject> rabbits = new List<GameObject>(); 


    void Start()
    {
        spawningArea = spawningFloor.transform.localScale.x * 5;
        for (int i = 0; i < 20; i++)
        {
            var rabbitPos = new Vector3(Random.Range(-spawningArea, spawningArea), 0, Random.Range(-spawningArea, spawningArea));
            GameObject currentRabbit = Instantiate(rabbitPrefab, rabbitPos, Quaternion.identity, rabbitParentCleaner.transform);
            currentRabbit.transform.name = rabbitNames[Random.Range(0, rabbitNames.Length)] + " " + i;         //Naming the rabbits with a name and random number to differeniate between other rabbits
            rabbits.Add(currentRabbit);
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}

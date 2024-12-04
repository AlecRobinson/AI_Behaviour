using Palmmedia.ReportGenerator.Core;
using System.Collections;
using System.Collections.Generic;
using TheKiwiCoder;
using TMPro;
using UnityEditor;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.UI;

public class UserInterface : MonoBehaviour
{
    public SpawningStart spawningStartScript;
    public Camera gameCamera;
    public GameObject defaultPos;

    //MainMenu
    public GameObject menuUI;
    public TMP_InputField rabbitInput;
    public TMP_InputField foxInput;

    //GameUI
    public GameObject GameUI;
    public TextMeshProUGUI foxCounter;
    public TextMeshProUGUI rabbitCounter;
    public int numFox;
    public int numRabbit;

    //FoxUI
    public GameObject FoxUI;
    public TextMeshProUGUI foxName;
    public TextMeshProUGUI foxGender;
    public TextMeshProUGUI foxAction;
    public TextMeshProUGUI foxGenes;
    private NavMeshAgent currentFox;

    //RabbitUI
    public GameObject RabbitUI;
    public TextMeshProUGUI rabbitGender;
    public TextMeshProUGUI rabbitName;
    public TextMeshProUGUI rabbitGenes;
    private NavMeshAgent currentRabbit;

    //Gizmo Variables
    public bool RabbitDetectionGizmosEnabled;
    public bool RabbitWanderGizmosEnabled;
    public bool FoxDetectionGizmosEnabled;
    public bool FoxWanderGizmosEnabled;

    private void Start()
    {
        menuUI.SetActive(true);
        GameUI.SetActive(false);
        RabbitUI.SetActive(false);
        FoxUI.SetActive(false);
    }

    private void Update()
    {
        GameObject[] foxes = GameObject.FindGameObjectsWithTag("Fox");
        foxCounter.text = "Foxes Left : " + foxes.Length;

        GameObject[] rabbits = GameObject.FindGameObjectsWithTag("Rabbit");

        int maleRabbits = 0;
        int femaleRabbits = 0;

        for (int i = 0; i < rabbits.Length; i++)
        {
            if (rabbits[i].gameObject.GetComponent<BehaviourTreeRunner>().tree.blackboard.rabbitGender == "Male")
            {
                maleRabbits++;
            }
            else
            {
                femaleRabbits++;
            }
        }
        rabbitCounter.text = "Male Rabbits: " + maleRabbits + " Female Rabbits: " + femaleRabbits;


        //FoxUI and RabbitUI
        if (Input.GetMouseButtonDown(0))
        {
            Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
            RaycastHit hit;
            if (Physics.Raycast(ray, out hit))
            {
                if (hit.transform.CompareTag("Fox"))
                {
                    currentFox = hit.transform.gameObject.GetComponent<NavMeshAgent>();
                    currentFox.GetComponent<AudioSource>().Play();
                    gameCamera.transform.position = hit.transform.GetChild(0).transform.position;
                    FoxUIInfo(currentFox);
                }
                if (hit.transform.CompareTag("Rabbit"))
                {
                    currentRabbit = hit.transform.gameObject.GetComponent<NavMeshAgent>();
                    currentRabbit.GetComponent<AudioSource>().Play();
                    gameCamera.transform.position = hit.transform.GetChild(0).transform.position;
                    RabbitUIInfo(currentRabbit);
                }
            }
        }
        if(FoxUI.activeSelf == true)
        {
            if (currentFox == null)
            {
                ExitUI(FoxUI);
            }
            else
            {
                FoxUIInfo(currentFox);
            }
        }
        
        if (RabbitUI.activeSelf == true)
        {
            if (currentRabbit == null)
            {
                ExitUI(RabbitUI);
            }
            else
            {
                RabbitUIInfo(currentRabbit);
            }
        }
    }

    public void FoxUIInfo(NavMeshAgent agent)
    {
        GameUI.SetActive(false);
        FoxUI.SetActive(true);
        gameCamera.transform.position = agent.transform.GetChild(0).transform.position;
        gameCamera.transform.rotation = agent.transform.GetChild(0).transform.rotation;
        FoxUtilityRunner foxScript = agent.GetComponent<FoxUtilityRunner>();
        foxAction.text = foxScript.actionName;
        foxName.text = foxScript.name;
        //foxGender.text = foxScript.gender;
        foxGenes.text = "Hunger: " + foxScript.hungryness + "        Tiredness: " + foxScript.tiredness + "        Repoduction: " + foxScript.repoduce + "\n" + "Discontemt: " + foxScript.UIdiscontempment; 
    }
    public void RabbitUIInfo(NavMeshAgent agent)
    {
        GameUI.SetActive(false);
        RabbitUI.SetActive(true);
        gameCamera.transform.position = agent.transform.GetChild(0).transform.position;
        gameCamera.transform.rotation = agent.transform.GetChild(0).transform.rotation;
        var blackboard = agent.GetComponent<BehaviourTreeRunner>().tree.blackboard;
        rabbitGender.text = blackboard.rabbitGender;
        rabbitName.text = agent.name;
        rabbitGenes.text = "Speed: " + blackboard.rabbitSpeed + "      Hunger: " + blackboard.hungryGene + "      Tiredness: " + blackboard.tiredGene + "      Repoduction: " + blackboard.repoduceGene;
    }



    public void TimeSliderUpdate(Slider slider)
    {
        Time.timeScale = slider.value;
    }

    public void StartSimulation()
    {
        int.TryParse(foxInput.text, out numFox);
        int.TryParse(rabbitInput.text, out numRabbit);
        if (numFox == 0)
        {
            numFox = 5; //Default if tryParse doesnt work
        }
        else if (numRabbit == 0)
        {
            numRabbit = 40; //Default if tryParse doesnt work
        }
        spawningStartScript.StartSpawning(numFox, numRabbit);

        menuUI.SetActive(false);
        GameUI.SetActive(true);
    }

    public void ExitUI(GameObject ExitingUI)
    {
        ExitingUI.SetActive(false);
        GameUI.SetActive(true);
        gameCamera.transform.position = defaultPos.transform.position;
        gameCamera.transform.rotation = defaultPos.transform.rotation;
    }

    //Switch case to work out what gizmos to turn on and off depending on UI user button clicks
    public void GizmoOffAndOn(string actionGiz)
    {
        switch (actionGiz)
        {
            case "RabbitDetectionGizmosEnabled":
                if (RabbitDetectionGizmosEnabled)
                {
                    RabbitDetectionGizmosEnabled = false;
                }
                else
                {
                    RabbitDetectionGizmosEnabled = true;
                }
                return;
            case "RabbitWanderGizmosEnabled":
                if (RabbitWanderGizmosEnabled)
                {
                    RabbitWanderGizmosEnabled = false;
                }
                else
                {
                    RabbitWanderGizmosEnabled = true;
                }
                return;
            case "FoxDetectionGizmosEnabled":
                if (FoxDetectionGizmosEnabled)
                {
                    FoxDetectionGizmosEnabled = false;
                }
                else
                {
                    FoxDetectionGizmosEnabled = true;
                }
                return;
            case "FoxWanderGizmosEnabled":
                if (FoxWanderGizmosEnabled)
                {
                    FoxWanderGizmosEnabled = false;
                }
                else
                {
                    FoxWanderGizmosEnabled = true;
                }
                return;
            default: return;
        }
    }

    public void MoreRabbits()
    {
        spawningStartScript.SpawningAdditionalRabbits();
    }
    public void MoreFoxes()
    {
        spawningStartScript.SpawningAdditionalFoxes();
    }

    public void StopSimulation()
    {
        GameObject[] foxes = GameObject.FindGameObjectsWithTag("Fox");
        foreach(GameObject fox in foxes)
        {
            spawningStartScript.foxes.Remove(fox);
            GameObject.Destroy(fox);
        }

        GameObject[] rabbits = GameObject.FindGameObjectsWithTag("Rabbit");
        foreach (GameObject rabbit in rabbits)
        {
            spawningStartScript.rabbits.Remove(rabbit);
            GameObject.Destroy(rabbit);
        }

        GameUI.SetActive(false);
        menuUI.SetActive(true);
    }
}

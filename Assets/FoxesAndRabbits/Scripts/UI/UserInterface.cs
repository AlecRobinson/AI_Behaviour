using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UserInterface : MonoBehaviour
{
    public TextMeshProUGUI foxCounter;
    public TextMeshProUGUI rabbitCounter;
    public TMP_InputField rabbitInput;
    public TMP_InputField foxInput;

    public GameObject menuUI;
    public GameObject GameUI;
    public GameObject RabbitUI;
    public GameObject FoxUI;

    public SpawningStart spawningStartScript;
    public int numFox;
    public int numRabbit;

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
        rabbitCounter.text = "Rabbits Left : " + rabbits.Length;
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
        RabbitUI.SetActive(false);
        FoxUI.SetActive(false);
    }
}

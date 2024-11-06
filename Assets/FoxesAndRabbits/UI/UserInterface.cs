using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UserInterface : MonoBehaviour
{
    public TextMeshProUGUI foxCounter;
    public TextMeshProUGUI rabbitCounter;

    public void TimeSliderUpdate(Slider slider)
    {
        Time.timeScale = slider.value;
    }

    private void Update()
    {
        GameObject[] foxes = GameObject.FindGameObjectsWithTag("Fox");
        foxCounter.text = "Foxes Left : " + foxes.Length;

        GameObject[] rabbits = GameObject.FindGameObjectsWithTag("Rabbit");
        rabbitCounter.text = "Rabbits Left : " + rabbits.Length;
    }
}

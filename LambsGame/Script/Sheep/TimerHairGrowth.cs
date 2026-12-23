using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TimerHairGrowth : MonoBehaviour
{
    public float timer;
    public float timerGrowth;

    void Start()
    {
        timer = timerGrowth;
    }

    void Update()
    {
        if(transform.GetChild(1).gameObject.active == false)
        {
            timer -= Time.deltaTime;
        }
        else if(transform.GetChild(1).gameObject.active == true)
        {
            timer = timerGrowth;
        }

        if (timer <= 0)
        {
            transform.GetChild(1).gameObject.SetActive(true);
            transform.GetChild(3).gameObject.SetActive(false);
            //transform.GetComponent<CutSpeep>().Activet = false;
            timer = timerGrowth;
        }
    }
}

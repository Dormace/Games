using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SwitchingFirstThirdPerson : MonoBehaviour
{
    public GameObject camPlayer;
    public GameObject transf3Player;
    public GameObject cam3Player;

    public faerManager faer;

    void Start()
    {
        
    }


    void Update()
    {
        if (Input.GetKeyDown(KeyCode.V))
        {
            camPlayer.GetComponent<Camera>().enabled = !camPlayer.GetComponent<Camera>().enabled;
            camPlayer.GetComponent<camera>().enabled = !camPlayer.GetComponent<camera>().enabled;
            camPlayer.GetComponent<AudioListener>().enabled = !camPlayer.GetComponent<AudioListener>().enabled;

            transf3Player.GetComponent<camer3Face>().enabled = !transf3Player.GetComponent<camer3Face>().enabled;
            cam3Player.GetComponent<Camera>().enabled = !cam3Player.GetComponent<Camera>().enabled;
            cam3Player.GetComponent<AudioListener>().enabled = !cam3Player.GetComponent<AudioListener>().enabled;

            if (!camPlayer.GetComponent<Camera>().enabled)
            {
                faer.camer = transf3Player.transform;
            }
            else
            {
                faer.camer = camPlayer.transform;
            }
        }
    }
}

using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GetInTheCar : MonoBehaviour
{
    public GameObject Player;
    public GameObject camPlayer;
    //public GameObject camCar;

    public position3Face targetPosition;
    public GameObject transf3Player;
    public GameObject cam3Player;
    public camer3Face camera3Face;

    public Transform targetCar;
    public Transform targetCapsule;

    public Transform camTargetPosition;
    public Transform camTargetCapsule;

    public GameObject car;
    public CarController carControl;

    public Transform spawnExit;

    public void GetInCar()
    {
        camPlayer.SetActive(false);
        Player.GetComponent<faerManager>().enabled = false;
        Player.GetComponent<move>().enabled = false;
        Player.GetComponent<SwitchingFirstThirdPerson>().enabled = false;
        //camCar.SetActive(true);

        targetPosition.target = targetCar;
        cam3Player.transform.position = camTargetPosition.position;
        cam3Player.transform.rotation = camTargetPosition.rotation;

        transf3Player.GetComponent<camer3Face>().enabled = true;
        cam3Player.GetComponent<Camera>().enabled = true;
        cam3Player.GetComponent<AudioListener>().enabled = true;

        camera3Face.target = car;

        car.GetComponent<CarController>().enabled = true;
    }

    public void GetOutOfCar()
    {
        camPlayer.SetActive(true);
        Player.GetComponent<faerManager>().enabled = true;
        Player.GetComponent<move>().enabled = true;
        Player.GetComponent<SwitchingFirstThirdPerson>().enabled = true;
        Player.transform.position = spawnExit.position;

        car.GetComponent<CarController>().enabled = false;

        transf3Player.GetComponent<camer3Face>().enabled = false;
        cam3Player.GetComponent<Camera>().enabled = false;
        cam3Player.GetComponent<AudioListener>().enabled = false;

        camera3Face.target = Player;

        targetPosition.target = targetCapsule;
        cam3Player.transform.position = camTargetCapsule.position;
        cam3Player.transform.rotation = camTargetCapsule.rotation;
    }

    void Start()
    {
        //targetCapsule = targetPosition.target;
    }


    void Update()
    {
        Ray ray = new Ray(camPlayer.transform.position, camPlayer.transform.forward);
        RaycastHit hit;
        if (Physics.Raycast(ray, out hit))
        {
            if (Input.GetKeyDown(KeyCode.E))
            {
                if (hit.collider.name == car.name)
                {
                    GetInCar();
                }
            }
        }

        if (car.GetComponent<CarController>().enabled)
        {
            if (Input.GetKeyDown(KeyCode.LeftAlt))
            {
                GetOutOfCar();
            }
        }
    }
}

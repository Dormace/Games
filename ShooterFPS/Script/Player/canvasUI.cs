using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class canvasUI : MonoBehaviour
{
    public Transform camer;
    //public Transform xend;

    public faerManager faer;

    public GameObject pricel;
    public GameObject pricelChar;

    public faerManager gun;
    //public Transform gunPricel;

    void Start()
    {
        
    }


    void Update()
    {
        Ray ray = new Ray(camer.transform.position, camer.transform.forward);
        RaycastHit hit;
        if (Physics.Raycast(ray, out hit))
        {
            //faer.xend.transform.LookAt(hit.point);
            pricelChar.transform.position = hit.point;
            //Debug.Log(xend.forward.x + " " + xend.forward.y);
        }

        if (gun.gun.transform.position != gun.gunPricel.position)
        {
            pricel.active = true;
        }
        else
        {
            pricel.active = false;
        }
    }
}

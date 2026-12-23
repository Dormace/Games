using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class position3Face : MonoBehaviour
{
    public Transform target;
    public Transform camera1;

    public camer3Face cam3;

    void Start()
    {
        
    }


    void Update()
    {
        gameObject.transform.position = target.transform.position;
        if (!cam3.enabled)
        {
            gameObject.transform.eulerAngles = new Vector3(camera1.transform.eulerAngles.x, target.transform.eulerAngles.y, 0);
        }
        //if (Input.GetKey(KeyCode.W))
        //{
        //    target.transform.rotation = gameObject.transform.rotation;
        //}
    }
}

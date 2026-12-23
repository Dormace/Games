using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class anim : MonoBehaviour
{
    public Animator animtr;

    void Start()
    {
        
    }


    void Update()
    {
        if (Input.GetKey(KeyCode.UpArrow))
        {
            animtr.SetBool("Anim1", true);
            animtr.SetBool("Anim2", false);
        }
        else if (Input.GetKey(KeyCode.DownArrow))
        {
            animtr.SetBool("Anim1", false);
            animtr.SetBool("Anim2", true);
        }
    }
}

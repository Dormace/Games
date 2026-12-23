using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class stamina : MonoBehaviour
{
    public bool Run;

    //public Slider heart;
    public Slider staminas;

    public float RangeMax;

    public float Stamina;
    public float Speed;

    void Update()
    {
        staminas.maxValue = RangeMax;
        staminas.value = Stamina;

        if (Stamina > RangeMax)
        {
            Stamina = RangeMax;
        }

        if (Run)
        {
            if (Input.GetKey(KeyCode.LeftShift))//&& (Input.GetKey(KeyCode.W) || Input.GetKey(KeyCode.A) || Input.GetKey(KeyCode.S) || Input.GetKey(KeyCode.D))
            {
                transform.position += transform.forward * Time.deltaTime * Speed;
                Stamina -= Time.deltaTime;
            }
            else
            {
                Stamina += Time.deltaTime;
            }
        }
        else
        {
            if (Stamina > 3)
            {
                Run = true;
            }
            else
            {
                Stamina += Time.deltaTime;
            }
        }

        if (staminas.value <= 0)
        {
            Run = false;
        }
    }
}

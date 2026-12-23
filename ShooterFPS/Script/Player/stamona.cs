using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class stamona : MonoBehaviour
{
    public bool Run;

    public Slider heart;
    public Slider stamina;

    public float RangeMax;

    public float Stamina;
    public float Speed;

    void Update()
    {
        stamina.maxValue = RangeMax;
        stamina.value = Stamina;

        if (Stamina > RangeMax)
        {
            Stamina = RangeMax;
        }

        if (Run)
        {
            if (Input.GetKey(KeyCode.LeftShift))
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

        if (stamina.value <= 0)
        {
            Run = false;
        }
    }
}

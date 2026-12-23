using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ChangeWeopen : MonoBehaviour
{
    public GameObject[] guns;
    public int caunt { get; set; }

    public faerManager Gun;

    void Start()
    {
        
    }


    void Update()
    {
        if (Input.GetKey(KeyCode.Alpha1))
        {
            caunt = 0;
            Change();
        }
        if (Input.GetKey(KeyCode.Alpha2))
        {
            caunt = 1;
            Change();
        }
    }

    public void Change()
    {
        for (int i = 0; i < guns.Length; i++)
        {
            if (guns[caunt] == guns[i])
            {
                guns[i].SetActive(true);
            }
            else
            {
                guns[i].SetActive(false);
            }
        }
        Gun.gun = guns[caunt];
        Gun.xend = guns[caunt].transform.GetChild(0);
        Gun.muzzleFlash = guns[caunt].transform.GetChild(0).transform.GetChild(0).GetComponent<ParticleSystem>();
    }
}

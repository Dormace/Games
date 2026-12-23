using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CutSpeep : MonoBehaviour
{
    public GameObject wool;//шерсть
    public GameObject Wool;
    public Transform spawnWool;
    public float Force;

    public bool Activet;

    void Start()
    {
        
    }


    void Update()
    {
        Ray ray = new Ray(Camera.main.transform.position, Camera.main.transform.forward);
        RaycastHit hit;
        if (Physics.Raycast(ray, out hit, 20))
        {
            if (Activet)
            {
                Wool = Instantiate(wool, spawnWool.position, Quaternion.identity);
                Wool.gameObject.GetComponent<Rigidbody>().AddForce((Vector3.up + Vector3.right) * Force, ForceMode.Impulse); //spawnWool.transform.forward * speed, ForceMode.Impulse  //-hit.normal

                Activet = false;
            }
        }
    }
}

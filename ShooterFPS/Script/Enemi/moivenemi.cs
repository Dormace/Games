using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

public class moivenemi : MonoBehaviour
{
    public NavMeshAgent peredvg;
    public GameObject terget;
    public float destination;

    //public Vector3 tergetRandom;
    public GameObject cube;

    void Start()
    {

    }


    void Update()
    {
        if (Vector3.Distance(transform.position, terget.transform.position) < destination) //двигаться на игрока
        {
            peredvg.SetDestination(terget.transform.position);
        }
        else
        {
            peredvg.SetDestination(cube.transform.position);
        }
    }

    private void OnCollisionEnter(Collision collision)//рандомное передвижение по навмешу
    {
        if (collision.gameObject.tag == "PointMove")
        {
            float x = Random.Range(2, 48);
            float z = Random.Range(2, 48);
            cube.transform.position = new Vector3(x, 0, z);
        }
    }
}

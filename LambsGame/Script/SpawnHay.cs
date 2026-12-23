using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SpawnHay : MonoBehaviour
{
    public GameObject Hay;
    public GameObject PointSpawn;
    public bool Spawn;

    public void SpawnHayObj()
    {
        Instantiate(Hay, PointSpawn.transform.position, Quaternion.identity);
    }
}

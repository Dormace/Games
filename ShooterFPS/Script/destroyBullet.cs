using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class destroyBullet : MonoBehaviour
{
    public float timaDestroy;

    void Update()
    {
        Destroy(gameObject, timaDestroy);
    }
}

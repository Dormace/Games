using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class loochero : MonoBehaviour
{
    public GameObject palyer;

    void Update()
    {
        transform.LookAt(palyer.transform);
    }
}

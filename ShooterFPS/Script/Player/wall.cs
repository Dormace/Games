using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class wall : MonoBehaviour
{
    public float minPositionX;
    public float maxPositionX;
    public float minPositionZ;
    public float maxPositionZ;

    void Update()
    {
        if (transform.position.x < minPositionX)
        {
            transform.position = new Vector3(minPositionX, transform.position.y, transform.position.z);
        }
        else if (transform.position.x > maxPositionX)
        {
            transform.position = new Vector3(maxPositionX, transform.position.y, transform.position.z);
        }

        else if (transform.position.z < minPositionZ)
        {
            transform.position = new Vector3(transform.position.x, transform.position.y, minPositionZ);
        }
        else if (transform.position.z > maxPositionZ)
        {
            transform.position = new Vector3(transform.position.x, transform.position.y, maxPositionZ);
        }
    }
}

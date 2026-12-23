using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class poletpuli : MonoBehaviour
{
    public Vector3 target;
    public float speed;

    public float timeDestroy;

    public void OnCollisionEnter(Collision collision)
    {
        if(collision.collider.tag == "Player")
        {
            Destroy(gameObject);
        }
    }

    void Update()
    {
        //transform.position = Vector3.MoveTowards(transform.position, target, speed * Time.deltaTime);
        //if (transform.position == target)
        //{
        //    Destroy(gameObject);
        //}
        //else
        //{
            Destroy(gameObject, timeDestroy);
        //}
    }
}

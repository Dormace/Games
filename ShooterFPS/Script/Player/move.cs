using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class move : MonoBehaviour
{
    public float speed;
    public Rigidbody rigi;
    public float horz;
    public float wert;

    public float fastSpeed;
    public float jump;
    private bool ground;

    private void FixedUpdate()
    {
        horz = Input.GetAxis("Horizontal");
        wert = Input.GetAxis("Vertical");
        Vector3 movement = new Vector3(horz, 0.0f, wert);
        transform.Translate(movement * speed * Time.fixedDeltaTime);

        //if (Input.GetKey(KeyCode.LeftShift))
        //{
        //    transform.Translate(movement * fastSpeed * Time.fixedDeltaTime);
        //}
        //else
        //{
        //    transform.Translate(movement * speed * Time.fixedDeltaTime);
        //}

        if (Input.GetKeyDown(KeyCode.Space) && ground)
        {
            rigi.AddForce(transform.up * Time.fixedDeltaTime * jump, ForceMode.Impulse);
        }
    }

    public void OnCollisionEnter(Collision collision)
    {
        if (collision.collider.tag == "Map")
        {
            ground = true;
        }
    }
    public void OnCollisionExit(Collision collision)
    {
        if (collision.collider.tag == "Map")
        {
            ground = false;
        }
    }
}

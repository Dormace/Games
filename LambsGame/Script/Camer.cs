using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Camer : MonoBehaviour
{
    public Transform Player;
    public Vector3 offset;
    public float sensitivity = 3; // чувствительность мышки
    public float limit = 80; // ограничение вращения по Y
    public float zoom = 0.25f; // чувствительность при увеличении, колесиком мышки
    private float X, Y;


    void Start()
    {
    }

    void Update()
    {
        X += Input.GetAxis("Mouse X") * sensitivity;
        Y += Input.GetAxis("Mouse Y") * sensitivity;
        Y = Mathf.Clamp(Y, -limit, limit);
        transform.localEulerAngles = new Vector3(-Y, 0, 0);
        Player.transform.localEulerAngles = new Vector3(0, X, 0);

        //X += -Input.GetAxis("Mouse Y");
        //Y = Input.GetAxis("Mouse X");
        //transform.localEulerAngles = new Vector3(Mathf.Clamp(X * sensitivity, -70, 70), transform.localEulerAngles.y);
        //Player.transform.Rotate(0, Y, 0);
    }
}

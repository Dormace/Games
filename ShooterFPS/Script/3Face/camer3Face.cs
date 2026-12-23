using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class camer3Face : MonoBehaviour
{
    public float x;
    public float y;
    [SerializeField] private float sensetiv;

    public GameObject target;

    public Transform cam;
    public float maxDistance;
    public LayerMask obstacles;

    public float angleX;

    public CarController car;

    void Start()
    {
        maxDistance = Vector3.Distance(cam.position, target.transform.position);
    }


    void Update()
    {
        x = -Input.GetAxis("Mouse Y");
        y = Input.GetAxis("Mouse X");
        angleX += x;
        //transform.eulerAngles = new Vector3(transform.eulerAngles.x + x, transform.eulerAngles.y + y, transform.eulerAngles.z);// Mathf.Clamp(transform.eulerAngles.x + x, -70, 70)
        transform.eulerAngles = new Vector3(Mathf.Clamp(angleX, -40, 70), transform.eulerAngles.y + y, transform.eulerAngles.z);

        if (car.enabled) return;

        target.transform.eulerAngles = new Vector3(target.transform.eulerAngles.x, transform.eulerAngles.y, target.transform.eulerAngles.z);
        target.transform.GetChild(0).eulerAngles = new Vector3(0, target.transform.GetChild(0).eulerAngles.y, target.transform.GetChild(0).eulerAngles.z);

        //ObstaclesReact();
    }

    void ObstaclesReact()
    {
        var distance = Vector3.Distance(cam.position, target.transform.position);
        RaycastHit hit;
        if (Physics.Raycast(target.transform.position, cam.position - target.transform.position, out hit, maxDistance, obstacles))
        {
            cam.position = hit.point;
        }
        else if (distance < maxDistance && !Physics.Raycast(cam.position, -cam.forward, 0.1f, obstacles))
        {
            cam.position -= cam.forward * 0.05f;
        }
    }
}

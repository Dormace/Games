using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class camera : MonoBehaviour
{
    private float x;
    private float y;
    [SerializeField] private float sensetiv;
    private Transform player;
    void Start()
    {
        player = transform.parent;
    }

    void Update()
    {
        x += -Input.GetAxis("Mouse Y");
        y = Input.GetAxis("Mouse X");
        transform.localEulerAngles = new Vector3(Mathf.Clamp(x * sensetiv, -70, 70), transform.localEulerAngles.y);
        player.transform.Rotate(0, Input.GetAxis("Mouse X"), 0);
    }
}

using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class Inventory : MonoBehaviour
{
    public GameObject[] obj;
    public Text[] textBt;
    public Button[] but;

    public int count;
    public int localCount;

    //public Transform hand;

    public GameObject cam;

    public GameObject CanvasInventory;

    //public faerManager faerMan;

    public void ChangeCount()
    {
        localCount = count;
        count = localCount;
    }

    public void ChangeWeopen()
    {
        for (int i = 0; i < obj.Length; i++)
        {
            if (obj[localCount] == obj[i])
            {
                obj[i].SetActive(true);
                //obj[i].transform.position = hand.position;
            }
            else
            {
                obj[i].SetActive(false);
            } 
        }
    }

    public void AddObject(GameObject objects)
    {
        //Debug.Log("work");
        for (int i = 0; i < obj.Length; i++)
        {
            if (obj[i] == null)
            {
                //Debug.Log(obj[i]);
                count = i;
                obj[i] = objects;
                objects.SetActive(false);
                textBt[i].text = objects.name;
                but[i].onClick.AddListener(ChangeCount);
                break;
            }
        }
    }

    void Start()
    {
        
    }


    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Q))
        {
            CanvasInventory.active = !CanvasInventory.active;
            Cursor.visible = !Cursor.visible;

            GetComponent<faerManager>().enabled = !GetComponent<faerManager>().enabled;
            cam.GetComponent<camera>().enabled = !cam.GetComponent<camera>().enabled;
            cam.GetComponent<options>().enabled = !cam.GetComponent<options>().enabled;

            if (Cursor.visible)
                Cursor.lockState = CursorLockMode.None;
            else
                Cursor.lockState = CursorLockMode.Locked;
        }
    }
}

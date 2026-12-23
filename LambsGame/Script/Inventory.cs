using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class Inventory : MonoBehaviour
{
    public Interaction interaction;
    public GameObject[] Item;
    public GameObject MainItem;

    public int scrolValua;
    public float sumScroll;

    public void SelectItem()
    {
        //scrolValua += System.Convert.ToInt32(Input.mouseScrollDelta.y * 0.3f);
        if (Input.mouseScrollDelta.y == 1)
        {
            sumScroll += 0.5f;// = System.Convert.ToInt32(sumScroll)
            scrolValua = System.Convert.ToInt32(sumScroll);
            //Debug.Log(Input.mouseScrollDelta.y);
            if (scrolValua >= Item.Length)// - 1
            {
                scrolValua = 0;
                sumScroll = -0.5f;
            }

            for (int i = 0; i < Item.Length; i++)
            {
                Item[i].SetActive(false);
            }
            Item[scrolValua].SetActive(true);
            MainItem = Item[scrolValua];
            if (scrolValua == 2)
            {
                if (interaction.countHay > 0)
                {
                    Item[2].SetActive(true);
                    MainItem = Item[2];
                }
                else
                {
                    Item[2].SetActive(false);
                }
            }
            if (scrolValua == 3)
            {
                if (interaction.countWool > 0)
                {
                    Item[3].SetActive(true);
                    MainItem = Item[3];
                }
                else
                {
                    Item[3].SetActive(false);
                }
            }
        }
        else if (Input.mouseScrollDelta.y == -1)
        {
            sumScroll -= 0.5f;
            scrolValua = System.Convert.ToInt32(sumScroll);
            //scrolValua--;
            //Debug.Log(Input.mouseScrollDelta.y);
            if (scrolValua < 0)
            {
                scrolValua = Item.Length - 1;
                sumScroll = Item.Length - 1;
            }

            for (int i = 0; i < Item.Length; i++)
            {
                Item[i].SetActive(false);
            }
            Item[scrolValua].SetActive(true);
            MainItem = Item[scrolValua];
            if (scrolValua == 2)
            {
                if (interaction.countHay > 0)
                {
                    Item[2].SetActive(true);
                    MainItem = Item[2];
                }
                else
                {
                    Item[2].SetActive(false);
                }
            }
            if (scrolValua == 3)
            {
                if (interaction.countWool > 0)
                {
                    Item[3].SetActive(true);
                    MainItem = Item[3];
                }
                else
                {
                    Item[3].SetActive(false);
                }
            }
        }

        if (Input.GetKeyDown(KeyCode.Alpha1))
        {
            for(int i = 0; i< Item.Length; i++)
            {
                Item[i].SetActive(false);
            }
            Item[0].SetActive(true);
            MainItem = Item[0];

            scrolValua = 0;
            sumScroll = 0.0f;
        }
        else if (Input.GetKeyDown(KeyCode.Alpha2))
        {
            for (int i = 0; i < Item.Length; i++)
            {
                Item[i].SetActive(false);
            }
            Item[1].SetActive(true);
            MainItem = Item[1];

            scrolValua = 1;
            sumScroll = 1.0f;
        }
        else if (Input.GetKeyDown(KeyCode.Alpha3))
        {
            for (int i = 0; i < Item.Length; i++)
            {
                Item[i].SetActive(false);
            }
            if(interaction.countHay > 0)
            {
                Item[2].SetActive(true);
                MainItem = Item[2];

                scrolValua = 2;
                sumScroll = 2.0f;
            }
        }
        else if (Input.GetKeyDown(KeyCode.Alpha4))
        {
            for (int i = 0; i < Item.Length; i++)
            {
                Item[i].SetActive(false);
            }
            if (interaction.countWool > 0)
            {
                Item[3].SetActive(true);
                MainItem = Item[3];

                scrolValua = 3;
                sumScroll = 3.0f;
            }
        }
        else if (Input.GetKeyDown(KeyCode.Alpha5))
        {
            for (int i = 0; i < Item.Length; i++)
            {
                Item[i].SetActive(false);
            }
            Item[4].SetActive(true);
            MainItem = Item[4];

            scrolValua = 4;
            sumScroll = 4.0f;
        }
        else if (Input.GetKeyDown(KeyCode.Alpha6))
        {
            for (int i = 0; i < Item.Length; i++)
            {
                Item[i].SetActive(false);
            }
            Item[5].SetActive(true);
            MainItem = Item[5];

            scrolValua = 5;
            sumScroll = 5.0f;
        }
        else if (Input.GetKeyDown(KeyCode.Alpha7))
        {
            for (int i = 0; i < Item.Length; i++)
            {
                Item[i].SetActive(false);
            }
            Item[6].SetActive(true);
            MainItem = Item[6];

            scrolValua = 6;
            sumScroll = 6.0f;
        }
        else if (Input.GetKeyDown(KeyCode.Alpha8))
        {
            for (int i = 0; i < Item.Length; i++)
            {
                Item[i].SetActive(false);
            }
            Item[7].SetActive(true);
            MainItem = Item[7];

            scrolValua = 7;
            sumScroll = 7.0f;
        }
    }

    //public GameObject[] obj;
    //public Text[] textBt;
    //public Button[] but;
    //public Image[] img;
    ////public bool[] IsObj;

    //public ChangeWeopen changWeop;

    //public GameObject StackOfHay;
    //public GameObject hay;

    //public int count;
    //public int localCount;

    //public int countWool;
    //public int countHay;

    ////public Transform hand;

    ////public GameObject cam;

    //public GameObject InventoryPanel;

    //public Text CountWoolPanel;
    //public Text CountHayPanel;
    //public Text CountWoolInv;
    //public Text CountHayInv;


    //public void ChangeCount()
    //{
    //    localCount = count;
    //    count = localCount;
    //}

    //public void ChangeWeopen()
    //{
    //    for (int i = 0; i < obj.Length; i++)
    //    {
    //        if (obj[localCount] == obj[i])
    //        {
    //            obj[i].SetActive(true);
    //            //obj[i].transform.position = hand.position;
    //        }
    //        else
    //        {
    //            obj[i].SetActive(false);
    //        }
    //    }
    //}

    //public void AddObject(GameObject objects)
    //{
    //    //Debug.Log("work");
    //    for (int i = 0; i < obj.Length; i++)
    //    {
    //        if (obj[i] == null && objects.name != StackOfHay.name)//&& obj[i].tag != "Wool"
    //        {
    //            //Debug.Log(obj[i]);
    //            count = i;
    //            obj[i] = objects;
    //            objects.SetActive(false);
    //            textBt[i].text = objects.name;
    //            but[i].onClick.AddListener(ChangeCount);
    //            //img[i].GetComponent<Image>().sprite = objects.GetComponent<Image>().sprite; //Resources.Load<Sprite>("");
    //            //IsObj[i] = true;
    //            break;
    //        }

    //        if (objects.name == StackOfHay.name)
    //        {
    //            countHay += 1;
    //            //if (obj[i] == null && obj[i] != hay)
    //            //{
    //            //    objects = hay;
    //            //    //Debug.Log(objects);
    //            //    count = i;
    //            //    obj[i] = objects;
    //            //    objects.SetActive(false);
    //            //    textBt[i].text = objects.name;
    //            //    but[i].onClick.AddListener(ChangeCount);
    //            //    //img[i].GetComponent<Image>().sprite = objects.GetComponent<Image>().sprite; //Resources.Load<Sprite>("");
    //            //    break;
    //            //}
    //        }

    //        if(objects.tag == "Wool")
    //        {
    //            countWool += 1;
    //            if (obj[i].name == objects.name)
    //            {
    //                Destroy(objects);
    //            }
    //            CountWoolPanel.text = countWool.ToString();
    //            CountWoolInv.text = countWool.ToString();
    //            break;
    //        }
    //        if (objects.name == "LowPolyHay")
    //        {
    //            countHay += 1;
    //            if (obj[i].name == objects.name)
    //            {
    //                Destroy(objects);
    //            }
    //            CountHayPanel.text = countHay.ToString();
    //            CountHayInv.text = countHay.ToString();
    //            break;
    //        }
    //    }
    //}

    //void Start()
    //{

    //}


    //void Update()
    //{
    //    CountWoolPanel.text = countWool.ToString();
    //    CountWoolInv.text = countWool.ToString();
    //    CountHayPanel.text = countHay.ToString();
    //    CountHayInv.text = countHay.ToString();

    //    if (Input.GetKeyDown(KeyCode.Q))
    //    {
    //        InventoryPanel.active = !InventoryPanel.active;
    //        Cursor.visible = !Cursor.visible;

    //        if (Cursor.visible)
    //            Cursor.lockState = CursorLockMode.None;
    //        else
    //            Cursor.lockState = CursorLockMode.Locked;
    //    }
    //}

}

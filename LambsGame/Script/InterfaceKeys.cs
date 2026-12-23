using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class InterfaceKeys : MonoBehaviour
{
    public Inventory inventory;
    public Interaction interaction;

    public GameObject keyE;
    public GameObject keyEStackOfHay;
    public GameObject keyQ;
    public GameObject keyF;
    public GameObject mouseLeftStritch;
    public GameObject mouseLeftFeed;

    public GameObject[] key;

    //public int countKey;

    void Start()
    {
        
    }

    public void SelectKey()
    {
        for (int i = 0; i < key.Length; i++)
        {
            key[i].SetActive(false);
        }
    }

    void Update()
    {
        inventory.SelectItem();

        Ray ray = new Ray(transform.position, transform.forward);
        RaycastHit hit;

        if (Physics.Raycast(ray, out hit, 30))
        {
            if (inventory.MainItem.name != null)
            {
                if (hit.collider.gameObject.tag == "Wool" || hit.collider.gameObject.tag == "Hay")
                {
                    //keyE.SetActive(true);
                    SelectKey();
                    key[0].SetActive(true);
                    //key[1].SetActive(false);
                    //countKey = 0;
                }
                else if (hit.collider.gameObject.name == "StackOfHay")
                {
                    //keyEStackOfHay.SetActive(true);
                    SelectKey();
                    //key[0].SetActive(false);
                    key[1].SetActive(true);
                    //countKey = 1;
                }
                else
                {
                    SelectKey();
                }

                if (hit.collider.gameObject.tag == "Sheep")
                {
                    if (inventory.MainItem.name == "Scissors" && hit.collider.transform.GetChild(1).gameObject.active == true)
                    {
                        //mouseLeftStritch.SetActive(true);
                        SelectKey();
                        key[4].SetActive(true);
                        //key[5].SetActive(false);
                        //key[2].SetActive(false);
                        //key[3].SetActive(false);
                        //key[0].SetActive(false);
                        //key[1].SetActive(false);
                        //countKey = 4;
                    }
                    else if (inventory.MainItem.name == "LowPolyHay" && hit.collider.transform.GetChild(1).gameObject.active == false)
                    {
                        if (interaction.countHay > 0)
                        {
                            //mouseLeftFeed.SetActive(true);
                            SelectKey();
                            key[5].SetActive(true);
                            //key[4].SetActive(false);
                            //key[2].SetActive(false);
                            //key[3].SetActive(false);
                            //key[0].SetActive(false);
                            //key[1].SetActive(false);
                            //countKey = 5;
                        }
                    }
                    else if (hit.collider.GetComponent<MoveSheep>().walkPlayer == false)//inventory.MainItem.name != "Scissors" && 
                    {
                        //if (inventory.MainItem.name != "Scissors")
                        //{
                        //keyQ.SetActive(true);
                        SelectKey();
                        key[2].SetActive(true);
                        //key[4].SetActive(false);
                        //key[5].SetActive(false);
                        //key[3].SetActive(false);
                        //key[0].SetActive(false);
                        //key[1].SetActive(false);
                        //countKey = 2;
                        //}
                    }
                    else if (hit.collider.GetComponent<MoveSheep>().walkPlayer == true)//inventory.MainItem.name != "Scissors" && 
                    {
                        //if (inventory.MainItem.name != "Scissors")
                        //{
                        //keyF.SetActive(true);
                        SelectKey();
                        key[3].SetActive(true);
                        //key[4].SetActive(false);
                        //key[5].SetActive(false);
                        //key[2].SetActive(false);
                        //key[0].SetActive(false);
                        //key[1].SetActive(false);
                        //countKey = 3;
                        //}
                    }
                    else
                    {
                        SelectKey();
                    }
                }
            }
        }
    }
}

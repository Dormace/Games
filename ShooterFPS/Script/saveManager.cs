using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;
using System.IO;

public class saveManager : MonoBehaviour
{
    dataHero myObject = new dataHero();

    public dataHero heroON;

    public GameObject playerCapcule;
    //[SerializeField] public GameObject[] mar;
    [SerializeField] public Inventory inventor;

    void Start()
    {
        
    }

    void Update()
    {
        if (Input.GetKey(KeyCode.T))
        {
            Save();
        }
        else if (Input.GetKey(KeyCode.Y))
        {
            Load();
        }

        //SaveJson

        if (Input.GetKey(KeyCode.F1))
        {
            SaveJson();
        }
        else if (Input.GetKey(KeyCode.F2))
        {
            LoadJson();
        }
    }

    public void Save()
    {
        PlayerPrefs.SetFloat("posX", transform.position.x);
        PlayerPrefs.SetFloat("posY", transform.position.y);
        PlayerPrefs.SetFloat("posZ", transform.position.z);

        PlayerPrefs.SetFloat("eulX", transform.eulerAngles.x);
        PlayerPrefs.SetFloat("eulY", transform.eulerAngles.y);
        PlayerPrefs.SetFloat("eulZ", transform.eulerAngles.z);

        PlayerPrefs.Save();
        //Debug.Log(PlayerPrefs.GetFloat("pos"));
    }

    public void Load()
    {
        //if (PlayerPrefs.HasKey("pos"))
        //{
        transform.position = new Vector3(PlayerPrefs.GetFloat("posX"), PlayerPrefs.GetFloat("posY"), PlayerPrefs.GetFloat("posZ"));

        transform.eulerAngles = new Vector3(PlayerPrefs.GetFloat("eulX"), PlayerPrefs.GetFloat("eulY"), PlayerPrefs.GetFloat("eulZ"));

        //PlayerPrefs.GetFloat("pos");
        //}
        //Debug.Log(PlayerPrefs.GetFloat("pos"));
    }

    public void SaveJson()
    {
        myObject.player = playerCapcule;
        //myObject.mar = mar;
        myObject.inventory = inventor;

        string json = JsonUtility.ToJson(myObject);
        StreamWriter sw = new StreamWriter("./jsonsave.json");
        sw.WriteLine(json);
        sw.Close();
    }

    public void LoadJson()
    {
        StreamReader sr = new StreamReader("./jsonsave.json");
        string json1 = sr.ReadLine();
        sr.Close();
        heroON = JsonUtility.FromJson<dataHero>(json1);

        if (heroON != null)
        {
            playerCapcule = heroON.player;
            //mar = heroON.mar;
            inventor = myObject.inventory;
        }
    }
}

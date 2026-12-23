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
    public GameObject cam;
    [SerializeField] public Interaction interaction;
    [SerializeField] public Inventory inventory;
    [SerializeField] public stamina staminas;
    [SerializeField] public MusicalAccompaniment musical;
    [SerializeField] public GameObject[] sheep;
    [SerializeField] public GameObject[] cubeNav;
    [SerializeField] public MoveSheep[] moveSheep;
    [SerializeField] public TimerHairGrowth[] timerHair;
    [SerializeField] public VoiceSheep[] voice;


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

        if (Input.GetKey(KeyCode.F5))
        {
            SaveJson();
        }
        else if (Input.GetKey(KeyCode.F6))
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
        myObject.Player = gameObject.transform;
        myObject.Player.position = gameObject.transform.position;
        myObject.Player.rotation = playerCapcule.transform.rotation;
        myObject.Camera = cam.transform;
        myObject.Camera.rotation = cam.transform.rotation;
        myObject.Interaction = interaction;
        myObject.Interaction.countWool = interaction.countWool;
        myObject.Interaction.countHay = interaction.countHay;
        myObject.Inventory = inventory;
        myObject.Inventory.MainItem = inventory.MainItem;
        myObject.Stamina = staminas;
        myObject.Stamina.Stamina = staminas.Stamina;
        myObject.Musical = musical;
        myObject.Musical.timer = musical.timer;
        for (int i = 0; i < sheep.Length; i++)
        {
            myObject.Sheep[i] = sheep[i].transform;
            myObject.Sheep[i].position = sheep[i].transform.position;
            myObject.Sheep[i].transform.GetChild(1).gameObject.active = sheep[i].transform.GetChild(1).gameObject.active;
            myObject.Sheep[i].transform.GetChild(3).gameObject.active = sheep[i].transform.GetChild(3).gameObject.active;
            myObject.Sheep[i].rotation = sheep[i].transform.rotation;
            myObject.CubeNav[i] = cubeNav[i].transform;
            myObject.CubeNav[i].position = cubeNav[i].transform.position;
            myObject.MoveSheep[i] = moveSheep[i];
            myObject.MoveSheep[i].isMov = moveSheep[i].isMov;
            //myObject.MoveSheep[i].isRotate = moveSheep[i].isRotate;
            myObject.MoveSheep[i].on = moveSheep[i].on;
            myObject.MoveSheep[i].two = moveSheep[i].two;
            myObject.MoveSheep[i].Paddock = moveSheep[i].Paddock;
            myObject.MoveSheep[i].isEat = moveSheep[i].isEat;
            myObject.MoveSheep[i].timerMov = moveSheep[i].timerMov;
            myObject.MoveSheep[i].timerCosts = moveSheep[i].timerCosts;
            myObject.MoveSheep[i].changeValue = moveSheep[i].changeValue;
            myObject.MoveSheep[i].walkPlayer = moveSheep[i].walkPlayer;
            myObject.TimerHairGrowth[i] = timerHair[i];
            myObject.TimerHairGrowth[i].timer = timerHair[i].timer;
            myObject.VoiceSheep[i] = voice[i];
            myObject.VoiceSheep[i].timer = voice[i].timer;
        }
        Debug.Log("SaveGame");
        string json = JsonUtility.ToJson(myObject);
        StreamWriter sw = new StreamWriter("./SaveGame.json");
        sw.WriteLine(json);
        sw.Close();
    }

    public void LoadJson()
    {
        StreamReader sr = new StreamReader("./SaveGame.json");
        string json1 = sr.ReadLine();
        sr.Close();
        heroON = JsonUtility.FromJson<dataHero>(json1);
        Debug.Log("LoadGame");
        if (heroON != null)
        {
            gameObject.transform.position = heroON.Player.transform.position;
            gameObject.transform.rotation = heroON.Player.transform.rotation;
            cam.transform.rotation = heroON.Camera.transform.rotation;
            interaction.countWool = heroON.Interaction.countWool;
            interaction.countHay = heroON.Interaction.countHay;
            inventory.MainItem = heroON.Inventory.MainItem;
            staminas.Stamina = heroON.Stamina.Stamina;
            musical.timer = heroON.Musical.timer;
            for (int i = 0; i < sheep.Length; i++)
            {
                sheep[i].transform.position = heroON.Sheep[i].position;
                sheep[i].transform.rotation = heroON.Sheep[i].rotation;
                sheep[i].transform.GetChild(1).gameObject.active = heroON.Sheep[i].transform.GetChild(1).gameObject.active;
                sheep[i].transform.GetChild(3).gameObject.active = heroON.Sheep[i].transform.GetChild(3).gameObject.active;
                cubeNav[i].transform.position = heroON.CubeNav[i].position;
                moveSheep[i].isMov = heroON.MoveSheep[i].isMov;
                //moveSheep[i].isRotate = heroON.MoveSheep[i].isRotate;
                moveSheep[i].on = heroON.MoveSheep[i].on;
                moveSheep[i].two = heroON.MoveSheep[i].two;
                moveSheep[i].Paddock = heroON.MoveSheep[i].Paddock;
                moveSheep[i].isEat = heroON.MoveSheep[i].isEat;
                moveSheep[i].timerMov = heroON.MoveSheep[i].timerMov;
                moveSheep[i].timerCosts = heroON.MoveSheep[i].timerCosts;
                moveSheep[i].changeValue = heroON.MoveSheep[i].changeValue;
                moveSheep[i].walkPlayer = heroON.MoveSheep[i].walkPlayer;
                timerHair[i].timer = heroON.TimerHairGrowth[i].timer;
                voice[i].timer = heroON.VoiceSheep[i].timer;
            }
        }
    }
}

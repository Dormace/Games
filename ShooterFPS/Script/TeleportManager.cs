using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class TeleportManager : MonoBehaviour
{
    //public GameObject player;
    public int sceneInd;//индекс сцены
    //public Scene scene;

    public dataHero data;
    [SerializeField] public Inventory inventor;

    public void OnTriggerEnter(Collider other)
    {
        if (other.tag == "Player")//other.tag == "Player"   other.gameObject == player
        {
            //DontDestroyOnLoad(player);//GameObject.Find("Player")
            SceneManager.LoadScene(sceneInd);
            //player = data.player;
            //inventor = data.inventory;
            //Application.LoadLevel(scene.buildIndex);
        }
    }

    //public void FixedUpdate()
    //{
    //    data.player = player;
    //    data.inventory = inventor;
    //}

    void Start()
    {
        
    }

    void Update()
    {
        
    }
}

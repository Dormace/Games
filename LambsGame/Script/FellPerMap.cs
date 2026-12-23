using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class FellPerMap : MonoBehaviour
{
    public void OnCollisionEnter(Collision collision)
    {
        if(collision.collider.name == "Player")
        {
            SceneManager.LoadScene(0, LoadSceneMode.Single);
        }
    }
}

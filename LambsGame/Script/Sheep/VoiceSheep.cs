using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class VoiceSheep : MonoBehaviour
{
    public float timer;
    public float timerRand;
    public float minTimer;
    public float maxTimer;

    public int count;
    public bool playAudio;

    public AudioClip voice0;
    public AudioClip voice1;
    public AudioSource audioSource;

    void Start()
    {
        
    }


    void Update()
    {
        if (playAudio)
        {
            audioSource.volume = 0.8f;
            if (count == 0)
            {
                audioSource.PlayOneShot(voice0);
                //audioSource.Play();
            }
            else if (count == 1)
            {
                audioSource.PlayOneShot(voice1);
                //audioSource.Play();
            }
            playAudio = false;
        }
        else if (!playAudio && !audioSource.isPlaying)
        {
            if (timer > 0)
            {
                timer -= Time.deltaTime;
                count = Random.Range(0, 2);//0-1
            }
            else if (timer <= 0)
            {
                timerRand = Random.Range(minTimer, maxTimer);
                timer = timerRand;
                playAudio = true;
            }
        }
    }
}

using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MusicalAccompaniment : MonoBehaviour
{
    public float timer;
    public float timerRand;
    public float minTimer;
    public float maxTimer;

    public int count;

    public bool playAudio;

    public AudioClip clip0;
    public AudioClip clip1;
    public AudioClip clip2;
    public AudioClip clip3;
    public AudioClip clip4;
    public AudioClip clip5;
    public AudioSource audioSource;

    void Start()
    {
        
    }


    void Update()
    {
        if (playAudio)
        {
            audioSource.volume = 0.1f;
            switch (count)
            {
                case 0:
                    audioSource.PlayOneShot(clip0);
                    break;
                case 1:
                    audioSource.PlayOneShot(clip1);
                    break;
                case 2:
                    audioSource.PlayOneShot(clip2);
                    break;
                case 3:
                    audioSource.PlayOneShot(clip3);
                    break;
                case 4:
                    audioSource.PlayOneShot(clip4);
                    break;
                case 5:
                    audioSource.PlayOneShot(clip5);
                    break;
            }
            playAudio = false;
        }
        else if (!playAudio && !audioSource.isPlaying)
        {
            if (timer > 0)
            {
                timer -= Time.deltaTime;
                count = Random.Range(0, 6);//0-5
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

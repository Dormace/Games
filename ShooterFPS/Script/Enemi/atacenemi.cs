using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class atacenemi : MonoBehaviour
{
    public GameObject target;
    public GameObject doolet;
    public GameObject spavn;
    //public float deley;

    public float speed;

    public float distance;

    public float timeFire;//тайминг выстрела
    public float fireRate;

    public AudioSource audioSource;
    public ParticleSystem muzzleFlash;

    void Start()
    {

    }


    void Update()
    {
        //deley += Time.deltaTime;
        if (Vector3.Distance(target.transform.position, transform.position) < distance && Time.time > timeFire)
        {
            timeFire = Time.time + 1 / fireRate;//тайминг выстрела

            Ray ray = new Ray(spavn.transform.position, spavn.transform.forward);
            RaycastHit hit;
            if (Physics.Raycast(ray, out hit))
            {
                poletpuli polet = Instantiate(doolet, spavn.transform.position, spavn.transform.rotation).GetComponent<poletpuli>();
                polet.gameObject.GetComponent<Rigidbody>().AddForce(spavn.transform.forward * speed, ForceMode.Impulse);
                //polet.target = target.transform.position;
                //deley = 0;
            }
            //if (deley > 1)
            //{

            //}

            audioSource.Play();
            muzzleFlash.Play();
        }
    }
}

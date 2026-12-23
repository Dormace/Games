using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class faerManager : MonoBehaviour
{
    public Transform camer;
    public Transform xend;
    public GameObject projecttail;
    public float speed;

    public GameObject gun;
    public Transform gunPricel;
    //public Transform gunPosition;

    private Vector3 gunPosition2;
    public float speedSwitch;
    public bool pricelGun;

    //public float force = 155;
    public float timeFire;//тайминг выстрела
    public float fireRate;
    private float fireRateGun;
    public float fireRatePistol;

    //public GameObject muzzleFlash;
    public ParticleSystem muzzleFlash;
    public AudioClip shotSFX;
    public AudioSource audioSource;

    public ChangeWeopen gunChange;

    public Inventory inventory;
    public GameObject[] nameObj;

    void Start()
    {
        //gunPosition.position = gun.GetComponent<Transform>().position;
        //gunPosition.position = gun.transform.position;
        gunPosition2 = gun.transform.localPosition;

        fireRateGun = fireRate;
    }

    void Update()
    {
        Ray ray = new Ray(camer.transform.position, camer.transform.forward);
        RaycastHit hit;
        if (Physics.Raycast(ray, out hit))
        {
            if (Input.GetKeyDown(KeyCode.E))
            {
                for (int i = 0; i < nameObj.Length; i++)
                {
                    if (hit.collider.name == nameObj[i].name)
                    {
                        inventory.AddObject(hit.collider.gameObject);
                    }
                }
            }
        }

        if (gunChange.guns[1].activeInHierarchy == true) 
            fireRate = fireRatePistol;
        else
            fireRate = fireRateGun;
        

        if (Input.GetMouseButtonDown(0) && Time.time > timeFire)
        {
            timeFire = Time.time + 1 / fireRate;//тайминг выстрела

            //Ray ray = new Ray(camer.transform.position, camer.transform.forward);
            //RaycastHit hit;
            if (Physics.Raycast(ray, out hit))
            {
                xend.LookAt(hit.point);
                projectTail classs = Instantiate(projecttail, xend.position, Quaternion.identity).gameObject.AddComponent<projectTail>();
                classs.gameObject.GetComponent<Rigidbody>().AddForce(xend.transform.forward * speed, ForceMode.Impulse);
                classs.transform.rotation = transform.rotation;
                classs.target = hit.point;

                //if (hit.rigidbody != null) //воздействие на физику обьекта
                //{
                //    hit.rigidbody.AddForce(-hit.normal * force);
                //}

                audioSource.Play();//PlayOneShot
                //Instantiate(muzzleFlash, xend.position, xend.rotation);
                muzzleFlash.Play();
            }
        }
        if (Input.GetMouseButton(1))
        {
            //gun.transform.position = gunPricel.position;//0.25, -0.25, 0.6    0f, -0.1f, 0.6f     2.25f, 1.45f, 2.6f   2f, 1.6f, 2.6f

            if (!pricelGun) return;
            if (gun.transform.localPosition != gunPosition2 && gun.transform.position != gunPricel.position) return;
            //pricelGun = true; //!pricelGun;//
            StartCoroutine(GunSwitcher());
        }
        if (Input.GetMouseButtonUp(1))
        {
            //gun.transform.localPosition = gunPosition2;//gunPosition.position

            if (pricelGun) return;
            if (gun.transform.localPosition != gunPosition2 && gun.transform.position != gunPricel.position) return;
            //pricelGun = false;
            StartCoroutine(GunSwitcher());
        }
    }

    public IEnumerator GunSwitcher()
    {
        if (pricelGun)
        {
            while (gun.transform.position != gunPricel.position)
            {
                gun.transform.position = Vector3.Lerp(gun.transform.position, gunPricel.position, Time.deltaTime * speedSwitch);
                yield return null;
            }
            pricelGun = false;
        }
        else
        {
            while (gun.transform.localPosition != gunPosition2)
            {
                gun.transform.localPosition = Vector3.Lerp(gun.transform.localPosition, gunPosition2, Time.deltaTime * speedSwitch);
                yield return null;
            }
            pricelGun = true;
        }
    }
}

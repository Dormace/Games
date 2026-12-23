using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

public class MoveSheep : MonoBehaviour
{
    public NavMeshAgent peredvg;
    //public GameObject terget;
    public float destination;

    //public Vector3 terget;
    public GameObject cube;

    //public GameObject cube2;

    //public GameObject[] CubeNavPoint;
    private bool isRotate;
    public bool isMov;
    public float minAngl;
    public float maxAngl;
    public bool on;
    public bool two;
    public bool tree;

    public bool Paddock;

    public bool isEat;

    public float timerMov;//таймер ходьбы
    public float timerCosts;//таймер чтобы стоять
    public float timeMaxCount;// выбор случайного числа для таймеров
    public float minTimerMov;//минимум для рандома timeMaxCount
    public float maxTimerMov;//максимум для рандома timeMaxCount

    public Vector3 maxRotate;
    public Vector3 minRotate;

    public float piterRotate;

    public bool changeValue;

    public bool walkPlayer;

    public GameObject Player;

    public Animator animtr;

    void Start()
    {
        isMov = true;
    }


    void Update()
    {
        //peredvg.SetDestination(terget.transform.position);
        //if (Vector3.Distance(transform.position, terget.transform.position) > destination) двигаться на игрока
        //{
        //    peredvg.SetDestination(terget.transform.position);
        //}

        //if (terget.x == transform.position.x) рандомное передвижение по карте
        //{
        //    float x = Random.Range(2, 48);
        //    float z = Random.Range(2, 48);
        //    cube.transform.position = new Vector3(x, 0, z);
        //}
        //else%
        //{
        //    peredvg.SetDestination(cube.transform.position);
        //}

        //peredvg.SetDestination(cube.transform.position);

        if (isMov)
        {
            //peredvg.SetDestination(cube.transform.position);

            if (walkPlayer)
            {
                peredvg.SetDestination(Player.transform.position);
                peredvg.stoppingDistance = 3;
                peredvg.speed = 5;

                animtr.SetBool("Mov", true);
                animtr.SetBool("Tail", false);

                isRotate = false;
                on = false;
                two = false;

                if (Vector3.Distance(transform.position, Player.transform.position) < 5)
                {
                    animtr.SetBool("Mov", false);
                }
                if (isEat)
                {
                    TimeMoveSheep();
                    animtr.SetBool("Mov", false);
                    animtr.SetBool("Tail", false);
                    animtr.SetBool("Eat", true);
                }
            }
            else
            {
                peredvg.SetDestination(cube.transform.position);
                peredvg.stoppingDistance = 0;
                peredvg.speed = 3;

                TimeMoveSheep();

                animtr.SetBool("Mov", true);
                animtr.SetBool("Tail", false);
            }

            //animtr.SetBool("Mov", true);
            //animtr.SetBool("Tail", false);
            //animtr.SetBool("Eat", false);
            //animtr.SetBool("SeeHead", false);
        }
        else
        {
            animtr.SetBool("Mov", false);
            if (!isEat)
            {
                animtr.SetBool("Tail", true);
                animtr.SetBool("Eat", false);
                animtr.SetBool("SeeHead", false);
            }
            else if (isEat)
            {
                animtr.SetBool("Tail", false);
                animtr.SetBool("Eat", true);
                animtr.SetBool("SeeHead", false);
            }

            if (walkPlayer)
            {
                isMov = true;
            }

            if (timerMov <= 0)
            {
                TimeMoveSheep();
            }
            peredvg.SetDestination(transform.position);
        }
        if (isRotate)
        {
            animtr.SetBool("Mov", false);

            if (on)
            {
                if (changeValue)
                {
                    maxRotate = new Vector3(transform.eulerAngles.x, transform.eulerAngles.y + maxAngl, transform.eulerAngles.z);
                    minRotate = new Vector3(transform.eulerAngles.x, transform.eulerAngles.y - minAngl, transform.eulerAngles.z);
                    changeValue = false;
                    if (maxRotate.y >= 360)
                    {
                        maxRotate.y = 350;
                    }
                    if (minRotate.y <= 0)
                    {
                        minRotate.y = 10;
                    }
                }

                transform.Rotate(0, piterRotate * Time.deltaTime, 0);
                if (transform.eulerAngles.y >= maxRotate.y)
                {
                    two = true;
                    on = false;
                }
            }

            if (two)
            {
                transform.Rotate(0, -(piterRotate * Time.deltaTime), 0);
                if (transform.eulerAngles.y <= minRotate.y)
                {
                    //tree = true;
                    //SelectTarget();
                    two = false;
                    
                    isMov = true;
                    isRotate = false;
                }
            }

            //if (tree)
            //{
            //    isRotate = false;
            //}
        }
        //else
        //{
        //    tree = false;
        //    isMov = true;
        //}

        if (transform.position.x < 190 && transform.position.x > 160 && transform.position.z > 190 && transform.position.z < 245)//transform.position.x > 190 || transform.position.x < 160 || transform.position.z < 190 || transform.position.z > 245
        {
            Paddock = true;
        }
        else
        {
            Paddock = false;
        }

        if (Paddock)
        {
            if(cube.transform.position.x > 190 || cube.transform.position.x < 160 || cube.transform.position.z < 190 || cube.transform.position.z > 245)//cube.transform.position.x > 190 || cube.transform.position.x < 160 || cube.transform.position.z < 190 || cube.transform.position.z > 245
            {
                cube.transform.position = new Vector3(180, 1, 207);//180, 1, 210
            }
        }
    }

    private void OnCollisionEnter(Collision collision)//рандомное передвижение по навмешу
    {
        if (collision.gameObject.tag == "PointMove")
        {
            float x = Random.Range(42, 296);
            float z = Random.Range(25, 445);
            cube.transform.position = new Vector3(x, 0, z);

            //if (collision.gameObject.transform.position == transform.position)
            //{
            //    float x = Random.Range(145, 190);
            //    float z = Random.Range(179, 243);
            //    cube.transform.position = new Vector3(x, 0, z);
            //}
            //else
            //{
            //    float x = Random.Range(42, 296);
            //    float z = Random.Range(25, 445);
            //    cube.transform.position = new Vector3(x, 0, z);
            //}

            if (Paddock)
            {
                x = Random.Range(160, 190);
                z = Random.Range(190, 245);
                cube.transform.position = new Vector3(x, 0, z);
            }

            //timeMaxCount = Random.Range(minTimerMov, maxTimerMov);
            //timerMov = timeMaxCount;
            //timerCosts = timeMaxCount;

            //Instantiate(cube, transform.position, transform.rotation);//создание обьекта

            RotateEnemi();
        }
    }

    public void RotateEnemi()
    {
        isMov = false;
        isRotate = true;
        on = true;
        two = false;
        changeValue = true;
    }

    public void TimeMoveSheep()
    {
        if (timerMov <= 0)
        {
            isMov = false;
            timerCosts -= Time.deltaTime;

            if (timerCosts < 0)
            {
                isMov = true;
                timeMaxCount = Random.Range(minTimerMov, maxTimerMov);
                timerMov = timeMaxCount;
                timerCosts = timeMaxCount;

                if (isEat)
                    isEat = false;
            }
        }
        else
        {
            timerMov -= Time.deltaTime;
        }


        //if(timerMov > 0)
        //{
        //    timerMov -= Time.deltaTime;
        //    isMov = true;
        //}
        //else if (timerMov < 0)
        //{
        //    isMov = false;
        //    timerCosts -= Time.deltaTime;
        //}

        //if (timerCosts < 0)
        //{
        //    isMov = true;

        //    timeMaxCount = Random.Range(minTimerMov, maxTimerMov);
        //    timerMov = timeMaxCount;
        //    timerCosts = timeMaxCount;
        //}
    }

    //public void SelectTarget()
    //{
    //    for (int i = 0; i < CubeNavPoint.Length; i++)
    //    {
    //        if (cube == CubeNavPoint[i])
    //        {
    //            if (i == CubeNavPoint.Length - 1)
    //            {
    //                cube = CubeNavPoint[0];
    //            }
    //            else
    //            {
    //                cube = CubeNavPoint[i + 1];
    //            }
    //            isMov = true;
    //            break;
    //        }
    //    }
    //}
}

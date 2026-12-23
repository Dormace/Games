using System.Collections;
using System.Collections.Generic;
using UnityEngine.UI;
using UnityEngine;

public class Interaction : MonoBehaviour
{
    public Inventory inventory;
    public CutSpeep cutSpeep;

    public SkinnedMeshRenderer skinnedMeshRenderer;

    public Mesh Empty;

    public Text textWool;
    public Text textHay;

    public int countWool;
    public int countHay;

    public GameObject gameMenu;

    // Start is called before the first frame update
    void Start()
    {
           
    }

    // Update is called once per frame
    void Update()
    {
        inventory.SelectItem();

        Ray ray = new Ray(transform.position,transform.forward);
        RaycastHit hit;

        if(Physics.Raycast(ray,out hit, 30))
        {
            if (Input.GetKeyDown(KeyCode.E))
            {
                if(hit.collider.gameObject.tag == "Wool")
                {
                    countWool++;
                    textWool.text = countWool.ToString();
                    Destroy(hit.collider.gameObject);
                }
                if (hit.collider.gameObject.tag == "Hay")
                {
                    countHay++;
                    textHay.text = countHay.ToString();
                    Destroy(hit.collider.gameObject);
                }
                if(hit.collider.gameObject.name == "StackOfHay")
                {
                    hit.collider.gameObject.GetComponent<SpawnHay>().SpawnHayObj();
                }
            }

            if (Input.GetKeyDown(KeyCode.Q))
            {
                if (hit.collider.gameObject.tag == "Sheep")
                {
                    hit.collider.GetComponent<MoveSheep>().walkPlayer = true;
                    hit.collider.transform.GetComponent<Animator>().SetBool("SeeHead", true);
                    hit.collider.transform.GetComponent<Animator>().SetBool("Mov", false);
                    hit.collider.transform.GetComponent<Animator>().SetBool("Eat", false);
                    hit.collider.transform.GetComponent<Animator>().SetBool("Tail", false);

                }
                else
                {
                    hit.collider.transform.GetComponent<Animator>().SetBool("SeeHead", false);
                }
            }
            if (Input.GetKeyDown(KeyCode.F))
            {
                if (hit.collider.gameObject.tag == "Sheep")
                {
                    hit.collider.GetComponent<MoveSheep>().walkPlayer = false;

                    hit.collider.GetComponent<MoveSheep>().cube.transform.position = hit.transform.position;
                }
            }

            if (Input.GetMouseButtonDown(0))
            {
                if (inventory.MainItem.name != null)
                {
                    if (inventory.MainItem.name == "Scissors")
                    {
                        if(hit.transform.tag == "Sheep" && hit.collider.transform.GetChild(1).gameObject.active == true)
                        {
                            hit.collider.transform.GetChild(1).gameObject.SetActive(false);
                            hit.collider.transform.GetChild(3).gameObject.SetActive(true);
                            cutSpeep = hit.collider.GetComponent<CutSpeep>();
                            cutSpeep.Activet = true;
                        }
                    }

                    if (inventory.MainItem.name == "LowPolyHay" && hit.collider.transform.GetChild(1).gameObject.active == false)
                    {
                        if (hit.transform.tag == "Sheep")
                        {
                            if (countHay > 0)
                            {
                                countHay--;
                                textHay.text = countHay.ToString();

                                hit.collider.transform.GetChild(1).gameObject.SetActive(true);
                                hit.collider.transform.GetChild(3).gameObject.SetActive(false);
                                hit.collider.GetComponent<MoveSheep>().timerMov = 0f;
                                hit.collider.GetComponent<MoveSheep>().timerCosts = 4f;
                                hit.collider.GetComponent<MoveSheep>().isEat = true;

                                hit.collider.transform.GetComponent<Animator>().SetBool("Mov", false);
                                hit.collider.transform.GetComponent<Animator>().SetBool("SeeHead", false);
                                hit.collider.transform.GetComponent<Animator>().SetBool("SeeHead", false);
                                hit.collider.transform.GetComponent<Animator>().SetBool("Eat", true);
                            }
                            else
                            {
                                hit.collider.transform.GetComponent<Animator>().SetBool("Eat", false);
                            }
                        }
                    }
                }
            }
        }

        if (Input.GetKeyDown(KeyCode.Escape))//&& gameMenu.active == false
        {
            ButtonMenu();
        }
    }

    public void ButtonMenu()
    {
        //gameMenu.active = !gameMenu.active;
        //gameObject.GetComponent<Camer>().enabled = !gameObject.GetComponent<Camer>().enabled;
        ////gameObject.GetComponent<options>().enabled = !gameObject.GetComponent<options>().enabled;
        //Cursor.visible = !Cursor.visible;
        //if (Cursor.visible)
        //    Cursor.lockState = CursorLockMode.None;
        //else if (!Cursor.visible) 
        //    Cursor.lockState = CursorLockMode.Locked;

        //gameObject.transform.parent.GetComponent<Inventory>().enabled = !gameObject.transform.parent.GetComponent<Inventory>().enabled;
        //gameObject.transform.parent.GetComponent<Move>().enabled = !gameObject.transform.parent.GetComponent<Move>().enabled;
        //gameObject.transform.parent.GetComponent<stamina>().enabled = !gameObject.transform.parent.GetComponent<stamina>().enabled;

        if (!gameMenu.active)
        {
            gameMenu.active = true;
            gameObject.GetComponent<Camer>().enabled = false;
            gameObject.GetComponent<options>().enabled = false;
            Cursor.visible = true;
            Cursor.lockState = CursorLockMode.None;

            gameObject.transform.parent.GetComponent<Inventory>().enabled = false;
            gameObject.transform.parent.GetComponent<Move>().enabled = false;
            gameObject.transform.parent.GetComponent<stamina>().enabled = false;
        }
        else if (gameMenu.active)
        {
            gameMenu.active = false;
            gameObject.GetComponent<Camer>().enabled = true;
            gameObject.GetComponent<options>().enabled = true;
            Cursor.visible = false;
            Cursor.lockState = CursorLockMode.Locked;

            gameObject.transform.parent.GetComponent<Inventory>().enabled = true;
            gameObject.transform.parent.GetComponent<Move>().enabled = true;
            gameObject.transform.parent.GetComponent<stamina>().enabled = true;
        }
    }
}

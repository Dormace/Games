using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Move : MonoBehaviour
{
    public float Speed = 5f;

    public float JumpForce = 300f;

    //что бы эта переменная работала добавьте тэг "Ground" на вашу поверхность земли
    private bool _isGrounded;
    private Rigidbody _rb;

    void Start()
    {
        _rb = GetComponent<Rigidbody>();
    }


    void FixedUpdate()
    {
        //обратите внимание что все действия с физикой 
        //желательно делать в FixedUpdate, а не в Update
        JumpLogic();

        // в даном случае допустимо использовать это здесь, но можно и в Update.
        // но раз уж вызываем здесь, то 
        // двигать будем используя множитель fixedDeltaTimе 
        MovementLogic();
    }

    private void MovementLogic()
    {
        float moveHorizontal = Input.GetAxis("Horizontal");

        float moveVertical = Input.GetAxis("Vertical");

        Vector3 movement = new Vector3(moveHorizontal, 0.0f, moveVertical);

        // что бы скорость была стабильной в любом случае
        // и учитывая что мы вызываем из FixedUpdate мы умножаем на fixedDeltaTimе
        transform.Translate(movement * Speed * Time.fixedDeltaTime);
    }

    private void JumpLogic()
    {
        if (Input.GetAxis("Jump") > 0)
        {
            if (_isGrounded)
            {
                // Обратите внимание что я делаю на основе Vector3.up а не на основе transform.up
                // если наш персонаж это шар -- его up может быть в том числе и вниз и влево и вправо. 
                // Но нам нужен скачек только вверх! Потому и Vector3.up
                _rb.AddForce(Vector3.up * JumpForce);
            }
        }
    }

    void OnCollisionEnter(Collision collision)
    {
        IsGroundedUpate(collision, true);
    }

    void OnCollisionExit(Collision collision)
    {
        IsGroundedUpate(collision, false);
    }

    private void IsGroundedUpate(Collision collision, bool value)
    {
        if (collision.gameObject.tag == ("Map"))
        {
            _isGrounded = value;
        }
    }

    //public Rigidbody rb;
    //public float Speed;

    //void Start()
    //{

    //}


    //void Update()
    //{
    //    //if (Input.GetKey(KeyCode.A)) // движение влево
    //    //{
    //    //    transform.position -= transform.right * Time.deltaTime * Speed;
    //    //}
    //    //if (Input.GetKey(KeyCode.D)) // движение вправо
    //    //{
    //    //    transform.position += transform.right * Time.deltaTime * Speed;
    //    //}

    //    //if (Input.GetKey(KeyCode.W)) // движение вперед
    //    //{
    //    //    transform.position += transform.forward * Time.deltaTime * Speed;
    //    //}

    //    //if (Input.GetKey(KeyCode.S)) // движение назад
    //    //{
    //    //    transform.position -= transform.forward * Time.deltaTime * Speed;
    //    //}
    //}

    //public Rigidbody rigi;
    //public float horz;
    //public float wert;

    ////public float fastSpeed;
    //public float jump;
    //private bool ground;

    //private void FixedUpdate()
    //{
    //    horz = Input.GetAxis("Horizontal");
    //    wert = Input.GetAxis("Vertical");
    //    Vector3 movement = new Vector3(horz, 0.0f, wert);
    //    //' transform.Translate(movement * Speed * Time.fixedDeltaTime);
    //    rb.AddForce(_movementVector * Speed, ForceMode.Impulse);
    //    //if (Input.GetKey(KeyCode.LeftShift))
    //    //{
    //    //    transform.Translate(movement * fastSpeed * Time.fixedDeltaTime);
    //    //}
    //    //else
    //    //{
    //    //    transform.Translate(movement * speed * Time.fixedDeltaTime);
    //    //}

    //    if (Input.GetKeyDown(KeyCode.Space) && ground)
    //    {
    //        rigi.AddForce(transform.up * Time.fixedDeltaTime * jump, ForceMode.Impulse);
    //    }
    //}

    //public void OnCollisionEnter(Collision collision)
    //{
    //    if (collision.collider.tag == "Map")
    //    {
    //        ground = true;
    //    }
    //}
    //public void OnCollisionExit(Collision collision)
    //{
    //    if (collision.collider.tag == "Map")
    //    {
    //        ground = false;
    //    }
    //}
}

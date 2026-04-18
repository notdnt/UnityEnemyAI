using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    private Rigidbody2D body;
    public float acceleration = 10.0f;
    public float speed = 5.0f;
    public float jumpForce = 7.0f;
    private bool grounded;
    private SpriteRenderer spriteRenderer;
    private Animator animation;



    void Start()
    {
        body = GetComponent<Rigidbody2D>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        animation = GetComponent<Animator>();
    }

    void Update()
    {
        float horizontalInput = Input.GetAxis("Horizontal");

        //Передвежение горизонтально
        if (Input.GetMouseButton(1))
        {
            Sprint();
        }
        else if (!(Input.GetMouseButton(1)))
        {
            Run();
        }


        //Переворот спрайта
        if (horizontalInput > 0)
            spriteRenderer.flipX = false;
        else if (horizontalInput < 0)
            spriteRenderer.flipX = true;

        if (Input.GetKey(KeyCode.Space) && grounded)
        {
            Jump();
        }

        //Прроигрывание анимаций
        bool moving = horizontalInput != 0;
        bool sprinting = Input.GetMouseButton(1);

        animation.SetBool("run", moving);
        animation.SetBool("sprint", moving && sprinting);
        animation.SetBool("jump", grounded == false);



    }

    //Функция прыжка
    private void Jump()
    {
        body.linearVelocity = new Vector2(body.linearVelocity.x, jumpForce);
        grounded = false;
    }

    //Функция спринта
    private void Sprint()
    {
        body.linearVelocity = new Vector2(Input.GetAxis("Horizontal") * (speed + acceleration), body.linearVelocity.y);
    }

    //
    private void Run()
    {
        body.linearVelocity = new Vector2(Input.GetAxis("Horizontal") * speed, body.linearVelocity.y);
    }

    //Проверка на соприкосновения
    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.tag == "Ground")
        {
            grounded = true;
        }
    }

}

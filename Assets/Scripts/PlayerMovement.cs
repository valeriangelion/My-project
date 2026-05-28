using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    
    public float speed = 5f;
    public float jumpspeed = 8f;
    private float direction = 0f;
    private Rigidbody2D player;

    public Transform GraundCheck;
    public float GraundCheckRadius;
    public LayerMask graundlayer;
    private bool isTouchingGraund;


    public void Start()
    {
        player = GetComponent<Rigidbody2D>();
    }

    public void Update()
    {
        isTouchingGraund = Physics2D.OverlapCircle(GraundCheck.position, GraundCheckRadius, graundlayer);
        direction = Input.GetAxis("Horizontal");
        if (direction > 0)
        {
            player.linearVelocity = new Vector2(direction * speed, player.linearVelocity.y);
        }
        else if (direction < 0f)
        {
            player.linearVelocity = new Vector2(direction * speed, player.linearVelocity.y);
        }
        else
        {
            player.linearVelocity = new Vector2(0, player.linearVelocity.y);

        }

        if (Input.GetButtonDown("Jump") && isTouchingGraund)
        {
            player.linearVelocity = new Vector2(player.linearVelocity.x, jumpspeed);
        }
    }

}
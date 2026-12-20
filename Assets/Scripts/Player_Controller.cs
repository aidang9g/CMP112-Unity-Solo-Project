using UnityEngine;
using System.Collections;
public class Player_Controller : MonoBehaviour
{ 
    public float speed = 5f;
    public float jumpHeight = 10f;
    private Rigidbody2D rb;
    private bool isGround = true;
    
    void Start()
    {
        rb = gameObject.GetComponent<Rigidbody2D>();
    }

    void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.tag == "Ground")
        {
            Debug.Log("ground");
            isGround = true;
        }
    }


    void FixedUpdate()
    {
        if (Input.GetKey(KeyCode.A) == true)
        {
            rb.linearVelocity = -(transform.right) * speed;
        }
        if (Input.GetKey(KeyCode.D) == true)
        {
            rb.linearVelocity = transform.right * speed;
        }
        if (Input.GetKey(KeyCode.Space) == true && isGround)
        {
            Debug.Log("Jumped");
            isGround = false;
            rb.linearVelocity = transform.up * jumpHeight;
        }
    }
}

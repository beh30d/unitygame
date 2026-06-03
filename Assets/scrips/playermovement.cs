using UnityEngine;

public class playermovement : MonoBehaviour

{
    public bool canMove = false;
    public Rigidbody rb;
    float speed = 10f;
    float sideForce = 15f;
    float jumpForce = 250f;
    bool isGrounded = false;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        // rb.AddForce(0, 400, 700);//itarish 
        //rb.linearVelocity = new Vector3(0, 0, speed); //odinakoviy skorost
    }

    // Update is called once per frame
    void Update()
    {
        if (!canMove)
        {
            rb.linearVelocity = Vector3.zero;
            return;
        }
        //rb.AddForce(0, 0, 5);
        rb.linearVelocity = new Vector3(0, rb.linearVelocity.y, speed);

        if (Input.GetKey(KeyCode.D))
        {
            // rb.linearVelocity = new Vector3(15, 0, rb.linearVelocity.z); 
            //ubast vniz
            rb.linearVelocity = new Vector3(sideForce, rb.linearVelocity.y, rb.linearVelocity.z);
        }
        else if (Input.GetKey(KeyCode.A))
        {
            rb.linearVelocity = new Vector3(-sideForce, rb.linearVelocity.y, rb.linearVelocity.z);
        }
        if (Input.GetKey(KeyCode.Space) && isGrounded)
        {
            rb.AddForce(Vector3.up * jumpForce);
            isGrounded = false;
        }
    }
    private void OnCollisionEnter(Collision other)
    {
        if (other.collider.tag == "Ground")
        {
            isGrounded = true;
        }

    }
}

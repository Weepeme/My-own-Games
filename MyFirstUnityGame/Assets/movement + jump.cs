using UnityEngine;

public class NewMonoBehaviourScript : MonoBehaviour
{
    public float groundCheckDistance = 0.6f;
    public bool isGrounded;
    private Rigidbody rb;
    public float speed = 5f;
    public float jumpForce = 7f;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody>();
        rb.constraints = RigidbodyConstraints.FreezeRotation;
    }

    // Update is called once per frame
    void Update()
    {
        {
            isGrounded = Physics.Raycast(transform.position, Vector3.down, groundCheckDistance);

            float x = Input.GetAxis("Horizontal"); // A / D
            float z = Input.GetAxis("Vertical");   // W / S

            Vector3 movement = new Vector3(x, 0f, z).normalized;

            rb.linearVelocity = new Vector3(
                movement.x * speed,
                rb.linearVelocity.y,
                movement.z * speed
            );

            if (Input.GetKeyDown(KeyCode.Space) && isGrounded)
            {
                rb.AddForce(Vector3.up * jumpForce, ForceMode.Impulse);
            }
        }
    }
    }


    

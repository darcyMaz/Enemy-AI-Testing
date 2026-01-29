using UnityEngine;

public class PlayerController : MonoBehaviour
{
    Rigidbody rb;
    [SerializeField] float speed = 4.0f;

    [SerializeField] float rotationSpeed = 2.0f;
    public float smoothing = 5f;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody>();
        
        // Player cannot in the x or z directions. I.e. they don't flail about after a collision.
        rb.constraints = RigidbodyConstraints.FreezeRotationZ | RigidbodyConstraints.FreezeRotationX;
    }

    // Update is called once per frame
    void Update()
    {
        Vector3 movement = Vector3.zero;

        if (Input.GetKey(KeyCode.W))
        {
            movement += new Vector3(0,0,1);
        }
        if (Input.GetKey(KeyCode.S))
        {
            movement += new Vector3(0, 0, -1);
        }
        if (Input.GetKey(KeyCode.D))
        {
            movement += new Vector3(1, 0, 0);
        }
        if (Input.GetKey(KeyCode.A))
        {
            movement += new Vector3(-1, 0, 0);
        }

        movement = movement.normalized;

        // Make it so it can't jump when it's not on the ground or whatever.
        if (Input.GetKeyDown(KeyCode.Space))
        {
            rb.AddForce(new Vector3(0,5,0), ForceMode.Impulse);
        }

        // transform.Translate(movement * speed * Time.deltaTime);
        rb.transform.position += movement * speed * Time.deltaTime;
    }

    private void LateUpdate()
    {
        
    }
}

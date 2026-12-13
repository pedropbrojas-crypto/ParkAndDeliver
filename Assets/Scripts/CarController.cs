using UnityEngine;

public class CarController : MonoBehaviour
{
    public float speed = 4f;
    public float turnSpeed = 180f;

    private Rigidbody2D rb;
    private float moveInput;
    private float turnInput;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    void Update()
    {
        moveInput = Input.GetAxisRaw("Vertical");
        turnInput = Input.GetAxisRaw("Horizontal");
    }

    void FixedUpdate()
    {
        if (moveInput != 0f)
        {
            Vector2 movement = (Vector2)transform.up
                * moveInput * speed * Time.fixedDeltaTime;

            rb.MovePosition(rb.position + movement);

            float direction = Mathf.Sign(moveInput);
            rb.MoveRotation(
                rb.rotation - turnInput * turnSpeed
                * Time.fixedDeltaTime * direction
            );
        }
    }
}
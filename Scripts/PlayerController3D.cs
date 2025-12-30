using UnityEngine;

public class PlayerController3D : MonoBehaviour
{
    public float maxForwardSpeed = 15f;
    public float maxBackwardSpeed = 7.5f;
    public float acceleration = 5f;
    public float deceleration = 8f;

    public float turnSpeed = 100f;
    public float steeringReturnSpeed = 8f;

    public Rigidbody rb;
    public PlayerInputState inputState;
    public BikeStats bikeStats;

    float moveInput;
    float speed;
    float steer;

    void Start()
    {
        if (rb == null)
            rb = GetComponent<Rigidbody>();

        if (bikeStats == null)
            bikeStats = GetComponent<BikeStats>();
    }

    void Update()
    {
        float f = 0f;
        float s = 0f;

        if (inputState != null)
        {
            if (inputState.accelerate) f += 1f;
            if (inputState.brake)      f -= 1f;

            if (inputState.turnLeft)   s -= 1f;
            if (inputState.turnRight)  s += 1f;
        }

        f += Input.GetAxisRaw("Vertical");
        s += Input.GetAxisRaw("Horizontal");

        f = Mathf.Clamp(f, -1f, 1f);
        s = Mathf.Clamp(s, -1f, 1f);

        moveInput = f;

        if (Mathf.Abs(s) > 0.01f)
            steer = Mathf.MoveTowards(steer, s, steeringReturnSpeed * Time.deltaTime);
        else
            steer = Mathf.MoveTowards(steer, 0f, steeringReturnSpeed * Time.deltaTime);

        steer = Mathf.Clamp(steer, -1f, 1f);
    }

    void FixedUpdate()
    {
        if (rb == null) return;

        float mul = 1f;
        if (bikeStats != null)
            mul = bikeStats.speedMultiplier;

        float fwd = maxForwardSpeed * mul;
        float back = maxBackwardSpeed * mul;

        float target = 0f;

        if (moveInput > 0f)
            target = fwd * moveInput;
        else if (moveInput < 0f)
            target = back * moveInput;

        float rate = Mathf.Abs(target) > Mathf.Abs(speed)
            ? acceleration
            : deceleration;

        speed = Mathf.MoveTowards(
            speed,
            target,
            rate * Time.fixedDeltaTime
        );

        Vector3 pos = transform.forward * (speed * Time.fixedDeltaTime);
        rb.MovePosition(rb.position + pos);

        if (Mathf.Abs(steer) > 0.001f && Mathf.Abs(speed) > 0.01f)
        {
            float t = steer * turnSpeed * Time.fixedDeltaTime;
            rb.MoveRotation(rb.rotation * Quaternion.Euler(0f, t, 0f));
        }
    }
}

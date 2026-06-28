using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CarHandler : MonoBehaviour
{
    [SerializeField] Rigidbody rb;

    float accelerationMultiplier = 3f;
    float breaksMultiplier = 15f;
    float steeringMultiplier = 5f;

    Vector2 input = Vector2.zero;

    void FixedUpdate()
    {
        if (input.y > 0)
            Accelerate();
        else
            rb.linearDamping = 0.2f;

        if (input.y < 0)
            Brake();

        Steer();
    }

    void Accelerate()
    {
        rb.linearDamping = 0f;
        rb.AddForce(rb.transform.forward * accelerationMultiplier * input.y);
    }

    void Brake()
    {
        if (rb.linearVelocity.z <= 0) return;
        rb.AddForce(rb.transform.forward * breaksMultiplier * input.y);
    }

    void Steer()
    {
        if (Mathf.Abs(input.x) <= 0f) return;
        rb.AddForce(rb.transform.right * steeringMultiplier * input.x);
    }

    public void SetInputVector(Vector2 inputVector)
    {
        inputVector.Normalize();
        input = inputVector;
    }

    public void Boost()
    {
        rb.AddForce(rb.transform.forward * 10f, ForceMode.Impulse);
    }
}
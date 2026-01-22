using UnityEngine;
using System.Collections;

[RequireComponent(typeof(Rigidbody))]
public class PlayerController : MonoBehaviour
{
    public float speed = 12f;
    public float gyroWeight = 0.03f;
    public float smoothFactor = 0.1f;
    public float deadZone = 0.15f;

    private Rigidbody rb;
    private Vector3 smoothInput;
    private Vector3 previousInput;

    IEnumerator Start()
    {
        rb = GetComponent<Rigidbody>();

        // allow sensors to initialize
        yield return new WaitForSeconds(0.2f);

        Input.gyro.enabled = true;
    }

    void Update()
    {
        Vector3 accel = Input.acceleration;
        Vector3 gyro = Input.gyro.rotationRateUnbiased;

        // Use accel.z instead of accel.y
        Vector3 combinedInput = new Vector3(
            accel.x + gyro.x * gyroWeight,
            0f,
            accel.y + gyro.y * gyroWeight
        );

        smoothInput = Vector3.Lerp(previousInput, combinedInput, smoothFactor);
        previousInput = smoothInput;

        if (Mathf.Abs(smoothInput.x) < deadZone) smoothInput.x = 0f;
        if (Mathf.Abs(smoothInput.z) < deadZone) smoothInput.z = 0f;

        if (smoothInput.magnitude > 1f) smoothInput.Normalize();
    }

    void FixedUpdate()
    {
        rb.AddForce(smoothInput * speed);
        rb.linearVelocity *= 0.98f;
    }
}





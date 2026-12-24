using UnityEngine;

public class WheelCarController : MonoBehaviour
{
    [Header("Wheel Colliders")]
    public WheelCollider frontLeft, frontRight, rearLeft, rearRight;

    [Header("Wheel Meshes")]
    public Transform frontLeftMesh, frontRightMesh, rearLeftMesh, rearRightMesh;

    [Header("Power")]
    public float motorTorque = 3500f;     // per wheel (all-wheel drive)
    public float brakeTorque = 7000f;
    public float maxSpeedKmh = 130f;

    [Header("Steering")]
    public float maxSteerAngle = 32f;     // angle at low speed
    public float minSteerAngle = 8f;      // angle at high speed
    public float highSpeedKmh = 100f;
    public float steerSmoothing = 6f;     // higher = snappier

    [Header("Grip and Stability")]
    public float grip = 2f;               // wheel friction stiffness
    public float downforce = 40f;
    public float antiRoll = 8000f;        // helps stop flipping
    public Vector3 centerOfMass = new Vector3(0, -0.8f, 0);

    Rigidbody rb;
    float currentSteer;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        rb.centerOfMass = centerOfMass;
        SetGrip(frontLeft); SetGrip(frontRight); SetGrip(rearLeft); SetGrip(rearRight);
    }

    void SetGrip(WheelCollider w)
    {
        WheelFrictionCurve f = w.forwardFriction;
        f.stiffness = grip;
        w.forwardFriction = f;

        WheelFrictionCurve s = w.sidewaysFriction;
        s.stiffness = grip;
        w.sidewaysFriction = s;
    }

    void FixedUpdate()
    {
        float v = Input.GetAxis("Vertical");
        float h = Input.GetAxis("Horizontal");

        float speedKmh = rb.linearVelocity.magnitude * 3.6f;
        float forwardSpeed = Vector3.Dot(rb.linearVelocity, transform.forward);

        // Braking: Space, or pressing the opposite direction while still moving
        bool opposite = Mathf.Abs(v) > 0.1f && Mathf.Abs(forwardSpeed) > 1.5f
                        && Mathf.Sign(v) != Mathf.Sign(forwardSpeed);
        bool braking = Input.GetKey(KeyCode.Space) || opposite;

        // Power (all four wheels), cut off at max speed
        float torque = (!braking && speedKmh < maxSpeedKmh) ? v * motorTorque : 0f;
        frontLeft.motorTorque = torque;
        frontRight.motorTorque = torque;
        rearLeft.motorTorque = torque;
        rearRight.motorTorque = torque;

        // Brake force (small engine braking when no key is pressed)
        float brake = braking ? brakeTorque : (Mathf.Abs(v) < 0.01f ? 600f : 0f);
        frontLeft.brakeTorque = brake;
        frontRight.brakeTorque = brake;
        rearLeft.brakeTorque = brake;
        rearRight.brakeTorque = brake;

        // Smooth steering, less angle at high speed
        float maxAngle = Mathf.Lerp(maxSteerAngle, minSteerAngle, Mathf.Clamp01(speedKmh / highSpeedKmh));
        float targetSteer = h * maxAngle;
        currentSteer = Mathf.Lerp(currentSteer, targetSteer, steerSmoothing * Time.fixedDeltaTime);
        frontLeft.steerAngle = currentSteer;
        frontRight.steerAngle = currentSteer;

        // Push the car into the ground at speed for stability
        rb.AddForce(-transform.up * downforce * rb.linearVelocity.magnitude);

        // Anti-roll bars
        ApplyAntiRoll(frontLeft, frontRight);
        ApplyAntiRoll(rearLeft, rearRight);

        UpdateWheel(frontLeft, frontLeftMesh);
        UpdateWheel(frontRight, frontRightMesh);
        UpdateWheel(rearLeft, rearLeftMesh);
        UpdateWheel(rearRight, rearRightMesh);
    }

    void ApplyAntiRoll(WheelCollider left, WheelCollider right)
    {
        float travelL = 1f, travelR = 1f;

        bool groundedL = left.GetGroundHit(out WheelHit hit);
        if (groundedL)
            travelL = (-left.transform.InverseTransformPoint(hit.point).y - left.radius) / left.suspensionDistance;

        bool groundedR = right.GetGroundHit(out hit);
        if (groundedR)
            travelR = (-right.transform.InverseTransformPoint(hit.point).y - right.radius) / right.suspensionDistance;

        float force = (travelL - travelR) * antiRoll;

        if (groundedL) rb.AddForceAtPosition(left.transform.up * -force, left.transform.position);
        if (groundedR) rb.AddForceAtPosition(right.transform.up * force, right.transform.position);
    }

    void UpdateWheel(WheelCollider col, Transform mesh)
    {
        col.GetWorldPose(out Vector3 pos, out Quaternion rot);
        mesh.position = pos;
        mesh.rotation = rot;
    }
}
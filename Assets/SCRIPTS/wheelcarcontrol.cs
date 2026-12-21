using UnityEngine;

public class WheelCarController : MonoBehaviour
{
    [Header("Wheel Colliders")]
    public WheelCollider frontLeft, frontRight, rearLeft, rearRight;

    [Header("Wheel Meshes (visual)")]
    public Transform frontLeftMesh, frontRightMesh, rearLeftMesh, rearRightMesh;

    public float motorTorque = 1500f;
    public float brakeTorque = 3000f;
    public float maxSteerAngle = 30f;

    void Start()
    {
        GetComponent<Rigidbody>().centerOfMass = new Vector3(0, -0.5f, 0);
    }

    void FixedUpdate()
    {
        float v = Input.GetAxis("Vertical");
        float h = Input.GetAxis("Horizontal");

        // Drive the rear wheels
        rearLeft.motorTorque = v * motorTorque;
        rearRight.motorTorque = v * motorTorque;

        // Steer the front wheels
        frontLeft.steerAngle = h * maxSteerAngle;
        frontRight.steerAngle = h * maxSteerAngle;

        // Brake with Space, and a light brake when no key is pressed
        float brake = Input.GetKey(KeyCode.Space) ? brakeTorque : (Mathf.Abs(v) < 0.01f ? 300f : 0f);
        frontLeft.brakeTorque = brake;
        frontRight.brakeTorque = brake;
        rearLeft.brakeTorque = brake;
        rearRight.brakeTorque = brake;

        UpdateWheel(frontLeft, frontLeftMesh);
        UpdateWheel(frontRight, frontRightMesh);
        UpdateWheel(rearLeft, rearLeftMesh);
        UpdateWheel(rearRight, rearRightMesh);
    }

    void UpdateWheel(WheelCollider col, Transform mesh)
    {
        col.GetWorldPose(out Vector3 pos, out Quaternion rot);
        mesh.position = pos;
        mesh.rotation = rot;
    }
}
using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class H4XCarController : MonoBehaviour
{
    [Header("Wheel Colliders")]
    public WheelCollider frontLeftCollider;
    public WheelCollider frontRightCollider;
    public WheelCollider rearLeftCollider;
    public WheelCollider rearRightCollider;

    [Header("Wheel Meshes")]
    public Transform frontLeftMesh;
    public Transform frontRightMesh;
    public Transform rearLeftMesh;
    public Transform rearRightMesh;

    [Header("Performance Specs")]
    public float maxMotorTorque = 2200f;
    public float maxBrakeTorque = 4000f;
    public float maxSteerAngle = 32f;
    public float nitroMultiplier = 1.9f;
    public float maxSpeedKmh = 280f;
    public float downforce = 140f;

    [Header("Nitro & Visual Effects")]
    public float nitroFuel = 100f;
    public ParticleSystem[] nitroFlames;
    public TrailRenderer[] skidMarks;
    public Light[] brakeLights;

    private Rigidbody rb;
    private float currentSpeedKmh;
    private bool isUsingNitro;
    private bool isBraking;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        rb.centerOfMass = new Vector3(0f, -0.55f, 0.25f);
    }

    void FixedUpdate()
    {
        float steerInput = Input.GetAxis("Horizontal");
        float accelInput = Input.GetAxis("Vertical");
        isBraking = Input.GetKey(KeyCode.Space) || accelInput < -0.1f;
        isUsingNitro = Input.GetKey(KeyCode.F) && nitroFuel > 0f && accelInput > 0.1f;

        currentSpeedKmh = rb.linearVelocity.magnitude * 3.6f;

        // Steering
        float currentSteer = steerInput * maxSteerAngle;
        frontLeftCollider.steerAngle = currentSteer;
        frontRightCollider.steerAngle = currentSteer;

        // Nitro Logic
        float torque = maxMotorTorque * accelInput;
        if (isUsingNitro)
        {
            torque *= nitroMultiplier;
            nitroFuel = Mathf.Max(0f, nitroFuel - Time.fixedDeltaTime * 22f);
            rb.AddForce(transform.forward * 9500f * Time.fixedDeltaTime, ForceMode.Acceleration);
        }
        else if (nitroFuel < 100f)
        {
            nitroFuel = Mathf.Min(100f, nitroFuel + Time.fixedDeltaTime * 6f);
        }

        // Speed Cap
        if (currentSpeedKmh < maxSpeedKmh)
        {
            rearLeftCollider.motorTorque = torque;
            rearRightCollider.motorTorque = torque;
        }
        else
        {
            rearLeftCollider.motorTorque = 0f;
            rearRightCollider.motorTorque = 0f;
        }

        // Braking
        float brake = Input.GetKey(KeyCode.Space) ? maxBrakeTorque : 0f;
        frontLeftCollider.brakeTorque = brake;
        frontRightCollider.brakeTorque = brake;
        rearLeftCollider.brakeTorque = brake;
        rearRightCollider.brakeTorque = brake;

        // Downforce for high-speed stability
        rb.AddForce(-transform.up * downforce * rb.linearVelocity.magnitude);

        UpdateWheelVisuals();
        UpdateEffects();
    }

    void UpdateWheelVisuals()
    {
        SyncWheel(frontLeftCollider, frontLeftMesh);
        SyncWheel(frontRightCollider, frontRightMesh);
        SyncWheel(rearLeftCollider, rearLeftMesh);
        SyncWheel(rearRightCollider, rearRightMesh);
    }

    void SyncWheel(WheelCollider col, Transform mesh)
    {
        if (col == null || mesh == null) return;
        col.GetWorldPose(out Vector3 pos, out Quaternion rot);
        mesh.position = pos;
        mesh.rotation = rot;
    }

    void UpdateEffects()
    {
        if (nitroFlames != null)
        {
            foreach (var flame in nitroFlames)
            {
                if (flame == null) continue;
                if (isUsingNitro && !flame.isPlaying) flame.Play();
                else if (!isUsingNitro && flame.isPlaying) flame.Stop();
            }
        }

        if (brakeLights != null)
        {
            foreach (var light in brakeLights)
            {
                if (light != null) light.enabled = isBraking;
            }
        }

        if (skidMarks != null)
        {
            bool emitSkid = isBraking && currentSpeedKmh > 30f;
            foreach (var trail in skidMarks)
            {
                if (trail != null) trail.emitting = emitSkid;
            }
        }
    }

    public float GetSpeedKmh() => currentSpeedKmh;
    public float GetNitroPercent() => nitroFuel / 100f;
}

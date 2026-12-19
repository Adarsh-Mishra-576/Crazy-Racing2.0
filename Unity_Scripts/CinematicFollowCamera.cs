using UnityEngine;

public class CinematicFollowCamera : MonoBehaviour
{
    public Transform target;
    public Vector3[] offsets = new Vector3[]
    {
        new Vector3(0f, 2.4f, -6.2f),   // Chase Camera
        new Vector3(0f, 3.8f, -8.5f),   // Far Chase Camera
        new Vector3(0f, 1.3f, 0.4f)     // Hood / Cockpit View
    };

    public float followSmooth = 8f;
    public float lookSmooth = 12f;
    public float baseFov = 60f;
    public float maxNitroFov = 78f;

    private int activeView = 0;
    private Camera cam;
    private H4XCarController carController;

    void Start()
    {
        cam = GetComponent<Camera>();
        if (target != null)
            carController = target.GetComponent<H4XCarController>();
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.C))
        {
            activeView = (activeView + 1) % offsets.Length;
        }
    }

    void LateUpdate()
    {
        if (target == null) return;

        Vector3 desiredPos = target.TransformPoint(offsets[activeView]);
        transform.position = Vector3.Lerp(transform.position, desiredPos, Time.deltaTime * followSmooth);

        Vector3 lookTarget = target.position + target.forward * 10f + Vector3.up * 1.1f;
        Quaternion desiredRot = Quaternion.LookRotation(lookTarget - transform.position);
        transform.rotation = Quaternion.Slerp(transform.rotation, desiredRot, Time.deltaTime * lookSmooth);

        if (cam != null && carController != null)
        {
            float speedRatio = Mathf.Clamp01(carController.GetSpeedKmh() / 260f);
            float targetFov = Mathf.Lerp(baseFov, maxNitroFov, speedRatio);
            cam.fieldOfView = Mathf.Lerp(cam.fieldOfView, targetFov, Time.deltaTime * 5f);
        }
    }
}

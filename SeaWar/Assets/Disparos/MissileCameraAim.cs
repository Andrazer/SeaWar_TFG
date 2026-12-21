using UnityEngine;
using UnityEngine.InputSystem;

public class MissileCameraAim : MonoBehaviour
{
    [Header("Sensibilidad y límites")]
    [SerializeField] private float sensitivityX = 0.18f;
    [SerializeField] private float sensitivityY = 0.18f;
    [SerializeField] private float minPitch = -25f;
    [SerializeField] private float maxPitch = 45f;
    [SerializeField] private float maxYawOffset = 75f;

    private bool isActive;
    private float yaw;
    private float pitch;
    private Quaternion initialLocalRotation;

    private void Awake()
    {
        initialLocalRotation = transform.localRotation;
    }

    public void SetActive(bool active)
    {
        isActive = active;

        if (active)
        {
            yaw = 0f;
            pitch = 0f;
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }
        else
        {
            transform.localRotation = initialLocalRotation;
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }
    }

    private void Update()
    {
        if (!isActive || Mouse.current == null) return;

        Vector2 delta = Mouse.current.delta.ReadValue();
        yaw = Mathf.Clamp(yaw + delta.x * sensitivityX, -maxYawOffset, maxYawOffset);
        pitch = Mathf.Clamp(pitch - delta.y * sensitivityY, minPitch, maxPitch);

        Quaternion yawRot = Quaternion.AngleAxis(yaw, Vector3.up);
        Quaternion pitchRot = Quaternion.AngleAxis(pitch, Vector3.right);
        transform.localRotation = initialLocalRotation * yawRot * pitchRot;
    }
}
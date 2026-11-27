using UnityEngine;

public class WaterBobAndTilt : MonoBehaviour
{
    [Header("Altura y Flotación Vertical")]
    public bool useInitialYAsBase = true;
    public float baseHeight = 0f;
    public float bobAmplitude = 0.25f;
    public float bobFrequency = 2f;

    [Header("Balanceo y Giro")]
    public float yawSpeed = 35f;
    [Tooltip("Inclinación máxima en grados")]
    public float tiltAngle = 12f;
    [Tooltip("Velocidad del balanceo")]
    public float tiltFrequency = 1.8f;

    [Header("Variación entre objetos")]
    public bool randomizePhase = true;

    private float phaseOffset;
    private float initialY;
    private float currentYaw;

    private void Start()
    {
        initialY = transform.position.y;
        currentYaw = transform.eulerAngles.y;
        phaseOffset = randomizePhase ? Random.Range(0f, Mathf.PI * 2f) : 0f;
    }

    private void Update()
    {
        float t = Time.time;
        float centerY = useInitialYAsBase ? initialY : baseHeight;

        // Subida y bajada suave
        Vector3 pos = transform.position;
        pos.y = centerY + Mathf.Sin(t * bobFrequency + phaseOffset) * bobAmplitude;
        transform.position = pos;

        // Giro continuo en Y + cabeceo y alabeo
        currentYaw += yawSpeed * Time.deltaTime;
        float pitchX = Mathf.Sin(t * tiltFrequency + phaseOffset) * tiltAngle;
        float rollZ = Mathf.Cos(t * (tiltFrequency * 0.85f) + phaseOffset) * tiltAngle;

        transform.rotation = Quaternion.Euler(pitchX, currentYaw, rollZ);
    }
}
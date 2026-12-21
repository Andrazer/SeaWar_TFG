using UnityEngine;
using UnityEngine.InputSystem;

public class MissileLauncher : MonoBehaviour
{
    [Header("Cámaras")]
    [SerializeField] private Camera shipCamera;
    [SerializeField] private Camera missileAimCamera;

    [Header("Disparo y puntería")]
    [SerializeField] private Transform missileFirePoint;
    [SerializeField] private GameObject missilePrefab;
    [SerializeField] private LayerMask aimMask;
    [SerializeField] private float maxAimDistance = 800f;
    [SerializeField] private float cooldown = 4f;

    [Header("Carga limitada (sin recarga)")]
    [SerializeField] private int remainingMissiles = 6;
    [SerializeField] private float missileDamage = 80f;

    [Header("Puntería y HUD")]
    [SerializeField] private MissileCameraAim missileCameraAim;
    [SerializeField] private GameObject aimReticleUI;

    [Header("Audio de lanzamiento")]
    [SerializeField] private AudioSource launchAudioSource;
    [SerializeField] private AudioClip missileLaunchClip;
    [SerializeField] [Range(0.5f, 1.5f)] private float minPitch = 0.95f;
    [SerializeField] [Range(0.5f, 1.5f)] private float maxPitch = 1.05f;

    private bool aimModeActive;
    private float nextFireTime;

    public int RemainingMissiles => remainingMissiles;
    public bool IsAimModeActive => aimModeActive;

    private void Awake()
    {
        if (launchAudioSource == null)
            launchAudioSource = GetComponentInChildren<AudioSource>();

        remainingMissiles = Mathf.Clamp(remainingMissiles, 0, 6);
        SetAimMode(false);
    }

    private void Update()
    {
        if (Keyboard.current == null) return;

        if (Keyboard.current.qKey.wasPressedThisFrame)
        {
            SetAimMode(!aimModeActive);
            return;
        }

        if (!aimModeActive) return;

        if (Keyboard.current.escapeKey.wasPressedThisFrame)
        {
            SetAimMode(false);
            return;
        }

        if (Keyboard.current.fKey.wasPressedThisFrame)
            TryFireMissile();
    }

    public void SetAimMode(bool active)
    {
        aimModeActive = active;

        if (shipCamera != null) shipCamera.enabled = !active;
        if (missileAimCamera != null) missileAimCamera.enabled = active;

        AudioListener shipListener = shipCamera != null ? shipCamera.GetComponent<AudioListener>() : null;
        AudioListener aimListener = missileAimCamera != null ? missileAimCamera.GetComponent<AudioListener>() : null;
        if (shipListener != null) shipListener.enabled = !active;
        if (aimListener != null) aimListener.enabled = active;

        if (aimReticleUI != null)
            aimReticleUI.SetActive(active);

        if (missileCameraAim != null)
            missileCameraAim.SetActive(active);
    }

    private void TryFireMissile()
    {
        if (remainingMissiles <= 0)
        {
            Debug.Log("No quedan misiles. Pulsa Q o Esc para volver a la cámara del barco.");
            return;
        }

        if (Time.time < nextFireTime || missilePrefab == null || missileFirePoint == null)
            return;

        Vector3 targetPoint = GetAimPoint();
        Vector3 launchDir = (targetPoint - missileFirePoint.position).sqrMagnitude > 0.01f
            ? (targetPoint - missileFirePoint.position).normalized
            : missileFirePoint.forward;

        GameObject go = Instantiate(missilePrefab, missileFirePoint.position, Quaternion.LookRotation(launchDir));

        if (go.TryGetComponent<GuidedMissile>(out GuidedMissile missile))
            missile.Init(targetPoint, missileDamage, transform.root);

        PlayFireSound();

        remainingMissiles = Mathf.Max(0, remainingMissiles - 1);
        nextFireTime = Time.time + cooldown;
    }

    private void PlayFireSound()
    {
        if (launchAudioSource == null) return;

        launchAudioSource.pitch = Random.Range(minPitch, maxPitch);

        if (missileLaunchClip != null)
            launchAudioSource.PlayOneShot(missileLaunchClip);
        else if (launchAudioSource.clip != null)
            launchAudioSource.PlayOneShot(launchAudioSource.clip);
    }

    private Vector3 GetAimPoint()
    {
        Camera cam = (missileAimCamera != null && missileAimCamera.enabled) ? missileAimCamera : shipCamera;
        if (cam == null)
            return missileFirePoint.position + missileFirePoint.forward * 150f;

        Ray ray = cam.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0f));
        if (Physics.Raycast(ray, out RaycastHit hit, maxAimDistance, aimMask))
            return hit.point;

        return ray.GetPoint(maxAimDistance);
    }
}
using UnityEngine;

public class AllyBillboardMarker : MonoBehaviour
{
    [SerializeField] private Camera targetCamera;
    [SerializeField] private float heightOffset = 10f;
    [SerializeField] private bool scaleWithDistance = true;
    [SerializeField] private float baseScale = 1f;
    [SerializeField] private float minScale = 0.5f;
    [SerializeField] private float maxScale = 2.5f;
    [SerializeField] private float referenceDistance = 80f;

    private void Awake()
    {
        if (targetCamera == null)
            targetCamera = Camera.main;
    }

    private void LateUpdate()
    {
        if (targetCamera == null)
            targetCamera = Camera.main;
        if (targetCamera == null)
            return;

        // Mantenerlo encima del barco sin heredar su rotación
        if (transform.parent != null)
        {
            Vector3 p = transform.parent.position;
            transform.position = new Vector3(p.x, p.y + heightOffset, p.z);
        }

        // Mirar a la cámara
        transform.forward = targetCamera.transform.forward;

        // Escala opcional para que no se pierda a lo lejos ni tape el barco de cerca
        if (scaleWithDistance)
        {
            float dist = Vector3.Distance(targetCamera.transform.position, transform.position);
            float factor = Mathf.Clamp(dist / referenceDistance, minScale, maxScale);
            transform.localScale = Vector3.one * (baseScale * factor);
        }
    }
}
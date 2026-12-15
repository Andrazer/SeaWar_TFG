using UnityEngine;
using UnityEngine.UI;

public class IconoFlotante : MonoBehaviour
{
    [Header("Seguimiento sin balanceo")]
    public Transform objetivo;
    [Tooltip("Distancia extra por encima de la parte superior del objeto (o desde su pivote si no usas parte superior real)")]
    public float offsetAltura = 1.2f;
    public bool usarParteSuperiorReal = true;
    public bool bloquearInclinacionHorizontal = true;

    [Header("Orientación a cámara")]
    public bool mirarCamara = true;

    [Header("Flotación vertical")]
    public bool flotar = false;
    public float amplitudFlote = 0.12f;
    public float velocidadFlote = 2.5f;

    [Header("Pulso de escala")]
    public bool pulsarEscala = true;
    public float escalaMinima = 0.92f;
    public float escalaMaxima = 1.15f;
    public float velocidadPulso = 3f;

    [Header("Parpadeo / Brillo")]
    public bool parpadearAlfa = false;
    [Range(0.1f, 1f)] public float alfaMinimo = 0.55f;
    public float alfaMaximo = 1f;
    public float velocidadParpadeo = 6f;

    [Tooltip("Opcional: asigna aquí la Image si el script está en el Canvas o en un objeto padre")]
    public Image imagenObjetivo;

    private Camera camaraPrincipal;
    private Vector3 escalaBase;
    private Color colorBase;
    private bool tieneColorBase;

    void Awake()
    {
        if (objetivo == null && transform.parent != null)
        {
            objetivo = transform.parent;
        }

        escalaBase = transform.localScale;

        if (imagenObjetivo == null)
        {
            imagenObjetivo = GetComponentInChildren<Image>();
        }

        if (imagenObjetivo != null)
        {
            colorBase = imagenObjetivo.color;
            tieneColorBase = true;
        }
    }

    void Start()
    {
        camaraPrincipal = Camera.main;
    }

    void LateUpdate()
    {
        if (objetivo != null)
        {
            float baseY = ObtenerAlturaBase(objetivo);
            float extraY = flotar ? Mathf.Sin(Time.time * velocidadFlote) * amplitudFlote : 0f;
            transform.position = new Vector3(objetivo.position.x, baseY + offsetAltura + extraY, objetivo.position.z);
        }

        if (mirarCamara)
        {
            if (camaraPrincipal == null)
            {
                camaraPrincipal = Camera.main;
            }

            if (camaraPrincipal != null)
            {
                if (bloquearInclinacionHorizontal)
                {
                    Vector3 dir = camaraPrincipal.transform.position - transform.position;
                    dir.y = 0f;
                    if (dir.sqrMagnitude > 0.0001f)
                    {
                        // Mira hacia la cámara manteniendo el icono recto en vertical
                        transform.rotation = Quaternion.LookRotation(-dir.normalized, Vector3.up);
                    }
                }
                else
                {
                    transform.forward = camaraPrincipal.transform.forward;
                }
            }
        }

        if (pulsarEscala)
        {
            float t = (Mathf.Sin(Time.time * velocidadPulso) + 1f) * 0.5f;
            float factor = Mathf.Lerp(escalaMinima, escalaMaxima, t);
            transform.localScale = escalaBase * factor;
        }

        if (parpadearAlfa && imagenObjetivo != null && tieneColorBase)
        {
            float tAlfa = (Mathf.Sin(Time.time * velocidadParpadeo) + 1f) * 0.5f;
            Color c = colorBase;
            c.a = Mathf.Lerp(alfaMinimo, alfaMaximo, tAlfa);
            imagenObjetivo.color = c;
        }
    }

    private float ObtenerAlturaBase(Transform target)
    {
        if (!usarParteSuperiorReal)
        {
            return target.position.y;
        }

        bool encontrado = false;
        float maxY = float.NegativeInfinity;

        Collider[] colliders = target.GetComponentsInChildren<Collider>();
        for (int i = 0; i < colliders.Length; i++)
        {
            if (colliders[i].enabled)
            {
                if (colliders[i].bounds.max.y > maxY)
                {
                    maxY = colliders[i].bounds.max.y;
                }
                encontrado = true;
            }
        }

        if (!encontrado)
        {
            Renderer[] renderers = target.GetComponentsInChildren<Renderer>();
            for (int i = 0; i < renderers.Length; i++)
            {
                if (renderers[i].enabled)
                {
                    if (renderers[i].bounds.max.y > maxY)
                    {
                        maxY = renderers[i].bounds.max.y;
                    }
                    encontrado = true;
                }
            }
        }

        return encontrado ? maxY : target.position.y;
    }
}
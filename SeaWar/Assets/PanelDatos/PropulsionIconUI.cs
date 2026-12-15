using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class PropulsionIconUI : MonoBehaviour
{
    [Header("Referencias")]
    public ShipStats shipStats;
    [Tooltip("Contenedor (ej. con Horizontal Layout Group) donde irán los iconos")]
    public Transform contenedorIconos;
    [Tooltip("Prefab de UI Image con el icono de la hélice")]
    public Image prefabIconoHelice;

    [Header("Configuración de iconos")]
    [Min(1)] public int cantidadIconos = 5;
    [Tooltip("Si es true, oculta los iconos que no corresponden; si es false, los atenúa/apaga")]
    public bool ocultarIconosInactivos = false;
    public Color colorActivo = Color.white;
    public Color colorInactivo = new Color(1f, 1f, 1f, 0.22f);

    private readonly List<Image> iconosInstanciados = new List<Image>();

    void Awake()
    {
        if (shipStats == null)
        {
            shipStats = FindFirstObjectByType<ShipStats>();
        }

        CrearIconos();
    }

    void OnEnable()
    {
        if (shipStats != null)
        {
            shipStats.OnPropulsionChanged += ActualizarIconos;
            ActualizarIconos(shipStats.currentPropulsion, shipStats.maxPropulsion);
        }
    }

    void OnDisable()
    {
        if (shipStats != null)
        {
            shipStats.OnPropulsionChanged -= ActualizarIconos;
        }
    }

    private void CrearIconos()
    {
        if (contenedorIconos == null || prefabIconoHelice == null) return;

        // Limpia hijos previos si los hubiera en modo edición/prueba
        for (int i = contenedorIconos.childCount - 1; i >= 0; i--)
        {
            Destroy(contenedorIconos.GetChild(i).gameObject);
        }
        iconosInstanciados.Clear();

        for (int i = 0; i < cantidadIconos; i++)
        {
            Image icono = Instantiate(prefabIconoHelice, contenedorIconos);
            icono.gameObject.name = $"Helice_{i + 1}";
            iconosInstanciados.Add(icono);
        }
    }

    public void ActualizarIconos(float actual, float maximo)
    {
        if (iconosInstanciados.Count == 0) return;

        float ratio = maximo > 0f ? Mathf.Clamp01(actual / maximo) : 0f;

        // Redondeo hacia arriba si hay algo de propulsión para que no desaparezca el último hasta llegar a 0,
        // o usa Mathf.RoundToInt / Mathf.FloorToInt según prefieras.
        int iconosActivos = actual <= 0f
            ? 0
            : Mathf.Clamp(Mathf.CeilToInt(ratio * iconosInstanciados.Count), 1, iconosInstanciados.Count);

        for (int i = 0; i < iconosInstanciados.Count; i++)
        {
            bool encendido = i < iconosActivos;
            Image img = iconosInstanciados[i];

            if (ocultarIconosInactivos)
            {
                img.gameObject.SetActive(encendido);
            }
            else
            {
                img.gameObject.SetActive(true);
                img.color = encendido ? colorActivo : colorInactivo;
            }
        }
    }
}
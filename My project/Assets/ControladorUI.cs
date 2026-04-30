using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class ControladorUI : MonoBehaviour
{
    [SerializeField] TMPro.TextMeshProUGUI textoFinal;

    [SerializeField] Button botonPosicionarse;
    [SerializeField] Button botonCorrer;
    [SerializeField] Slider sliderVelocidad;
    [SerializeField] ControladorPosta controladorPosta;

    void Start()
    {
        // Ocultar mensaje de finalización al inicio
        if (textoFinal != null)
            textoFinal.gameObject.SetActive(false);

        // Configurar slider: mínimo 1, máximo 3
        if (sliderVelocidad != null)
        {
            sliderVelocidad.minValue = 1f;
            sliderVelocidad.maxValue = 3f;
            sliderVelocidad.value = 2f;
            sliderVelocidad.onValueChanged.AddListener(OnSliderCambiado);
        }

        // Conectar botones
        if (botonPosicionarse != null)
            botonPosicionarse.onClick.AddListener(OnPosicionarse);

        if (botonCorrer != null)
            botonCorrer.onClick.AddListener(OnCorrer);
    }

    // ──────────────────────────────────────────────
    // Botón "Posicionarse"
    // ──────────────────────────────────────────────
    void OnPosicionarse()
    {
        if (textoFinal != null)
            textoFinal.gameObject.SetActive(false);

        controladorPosta.Posicionarse();
    }

    // ──────────────────────────────────────────────
    // Botón "Correr"
    // ──────────────────────────────────────────────
    void OnCorrer()
    {
        controladorPosta.Correr(GetVelocidad());
    }

    // ──────────────────────────────────────────────
    // Slider de velocidad
    // ──────────────────────────────────────────────
    void OnSliderCambiado(float valor)
    {
        controladorPosta.ActualizarVelocidad(valor);
    }

    // ──────────────────────────────────────────────
    // Devuelve la velocidad actual del slider
    // ──────────────────────────────────────────────
    public float GetVelocidad()
    {
        if (sliderVelocidad != null)
            return sliderVelocidad.value;
        return 2f;
    }

    // ──────────────────────────────────────────────
    // Llamado por ControladorPosta al finalizar la carrera
    // ──────────────────────────────────────────────
    public void MostrarFinalizacion()
    {
        if (textoFinal != null)
        {
            textoFinal.gameObject.SetActive(true);
            textoFinal.text = "¡Carrera Finalizada!";
        }
    }
}

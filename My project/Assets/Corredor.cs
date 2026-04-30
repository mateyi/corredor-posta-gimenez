using UnityEngine;

public class Corredor : MonoBehaviour
{
    [SerializeField] Transform target;

    [SerializeField] float speed;

    float distance;

    bool corriendo = false;
    int pasos = 0;
    ControladorPosta controladorPosta;

    // Canvas World Space - texto encima de la esfera
    TMPro.TextMeshPro textoPasos;

    void Start()
    {
        // Buscar el TextMeshPro hijo (World Space)
        textoPasos = GetComponentInChildren<TMPro.TextMeshPro>();
        if (textoPasos != null)
            textoPasos.text = "0";
    }

    void Update()
    {
        if (!corriendo) return;
        if (target == null) return;

        float step = speed * Time.deltaTime;

        transform.position = Vector3.MoveTowards(transform.position, target.position, step);

        distance = Vector3.Distance(transform.position, target.position);

        pasos++;
        if (textoPasos != null)
            textoPasos.text = pasos.ToString();

        Debug.Log("Distancia: " + Mathf.Round(distance));

        // Llegó al objetivo
        if (distance <= 0.05f)
        {
            corriendo = false;
            transform.position = target.position;
            controladorPosta.CorredorLlego(this);
        }
    }

    // Llamado por ControladorPosta para iniciar la carrera
    public void IniciarCarrera(Transform nuevoTarget, float velocidad, ControladorPosta cp)
    {
        target = nuevoTarget;
        speed = velocidad;
        controladorPosta = cp;
        pasos = 0;
        corriendo = true;
    }

    // Llamado por ControladorPosta al posicionarse
    public void Posicionarse(Transform posicion)
    {
        transform.position = posicion.position;
        corriendo = false;
        pasos = 0;
        if (textoPasos != null)
            textoPasos.text = "0";
    }

    public void SetSpeed(float velocidad)
    {
        speed = velocidad;
    }

    public float GetSpeed()
    {
        return speed;
    }
}

using System.Collections.Generic;
using UnityEngine;

public class ControladorPosta : MonoBehaviour
{
    [SerializeField] List<Transform> objetivos;
    [SerializeField] List<Corredor> corredores;
    [SerializeField] int cantidadVueltas;

    // Índice del corredor actualmente corriendo (0=Rojo, 1=Azul, 2=Verde, 3=Amarillo)
    int corredorActual = 0;

    // Vueltas completadas (una vuelta = todos los corredores corrieron una vez)
    int vueltasCompletadas = 0;

    bool carreraActiva = false;
    bool posicionados = false;

    ControladorUI controladorUI;

    void Start()
    {
        controladorUI = FindFirstObjectByType<ControladorUI>();
    }

    // ──────────────────────────────────────────────
    // Llamado por el botón "Posicionarse" (via ControladorUI)
    // ──────────────────────────────────────────────
    public void Posicionarse()
    {
        if (carreraActiva) return;

        // Cada corredor va a su objetivo de inicio:
        // Rojo   → objetivo[0]
        // Azul   → objetivo[1]
        // Verde  → objetivo[2]
        // Amarillo → objetivo[3]
        for (int i = 0; i < corredores.Count; i++)
        {
            corredores[i].Posicionarse(objetivos[i]);
        }

        corredorActual = 0;
        vueltasCompletadas = 0;
        posicionados = true;

        Debug.Log("Corredores posicionados. Listos para correr.");
    }

    // ──────────────────────────────────────────────
    // Llamado por el botón "Correr" (via ControladorUI)
    // ──────────────────────────────────────────────
    public void Correr(float velocidad)
    {
        if (!posicionados || carreraActiva) return;

        carreraActiva = true;
        corredorActual = 0;
        LanzarSiguienteCorredor(velocidad);
    }

    // ──────────────────────────────────────────────
    // Lanza al corredor actual hacia su próximo objetivo
    // Loop: Rojo→Azul, Azul→Verde, Verde→Amarillo, Amarillo→Rojo
    // ──────────────────────────────────────────────
    void LanzarSiguienteCorredor(float velocidad)
    {
        int targetIndex = (corredorActual + 1) % corredores.Count;
        Transform objetivo = objetivos[targetIndex];

        corredores[corredorActual].IniciarCarrera(objetivo, velocidad, this);

        Debug.Log("Corredor " + corredorActual + " corriendo hacia objetivo " + targetIndex);
    }

    // ──────────────────────────────────────────────
    // Llamado por Corredor cuando llega al objetivo
    // ──────────────────────────────────────────────
    public void CorredorLlego(Corredor corredor)
    {
        Debug.Log("Corredor " + corredorActual + " llegó.");

        // El siguiente corredor comienza desde la posición actual del corredor que llegó
        // Avanzamos el índice
        corredorActual = (corredorActual + 1) % corredores.Count;

        // Si completamos un ciclo completo (volvemos al corredor 0) → vuelta completada
        if (corredorActual == 0)
        {
            vueltasCompletadas++;
            Debug.Log("Vuelta completada: " + vueltasCompletadas + "/" + cantidadVueltas);

            if (vueltasCompletadas >= cantidadVueltas)
            {
                carreraActiva = false;
                posicionados = false;
                Debug.Log("¡Carrera finalizada!");
                controladorUI.MostrarFinalizacion();
                return;
            }
        }

        // Lanzar al siguiente corredor con la misma velocidad del slider
        float velocidadActual = controladorUI.GetVelocidad();
        LanzarSiguienteCorredor(velocidadActual);
    }

    // ──────────────────────────────────────────────
    // Actualiza la velocidad de todos los corredores en tiempo real
    // ──────────────────────────────────────────────
    public void ActualizarVelocidad(float velocidad)
    {
        foreach (Corredor c in corredores)
        {
            c.SetSpeed(velocidad);
        }
    }
}

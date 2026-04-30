using UnityEngine;
using UnityEngine.SceneManagement; // Necesario para recargar escenas si decides usarlas aquí
using System.Collections.Generic;
using TMPro;

public class CheckpointManager : MonoBehaviour
{
    [Header("Configuración de Carrera")]
    public int vueltasTotales = 0; // Puedes ajustar el número de vueltas en el Inspector
    public List<Transform> checkpoints = new List<Transform>();

    [Header("Interfaz (HUD)")]
    public TMP_Text textoVueltas;
    public TMP_Text textoTiempo;

    [Header("Pantalla de Meta (Victoria)")]
    public GameObject panelMeta; // Arrastra aquí tu GameObject "META" (Panel de victoria)
    public TMP_Text textoTiempoFinal; // Arrastra aquí el texto del tiempo final dentro de "META"

    // Variables Internas
    [HideInInspector] public Transform lastCheckpoint;
    private int nextCheckpointIndex = 0;
    private int vueltaActual = 0; // Empezamos en la vuelta 1
    private float tiempoTranscurrido = 0f;
    private bool carreraTerminada = false;

    void Start()
    {
        // Asegurarnos de que el panel de META esté oculto al inicio
        if (panelMeta != null) panelMeta.SetActive(false);

        // El tiempo corre normal al empezar (por si lo detuvo un menú de pausa)
        Time.timeScale = 1f;

        if (checkpoints.Count > 0)
        {
            lastCheckpoint = checkpoints[0]; // El primer checkpoint de la lista es la SALIDA/META

            // Configuración automática de Colliders para todos los checkpoints
            foreach (Transform cp in checkpoints)
            {
                if (cp.GetComponent<BoxCollider>() == null)
                {
                    BoxCollider box = cp.gameObject.AddComponent<BoxCollider>();
                    box.isTrigger = true;
                    box.size = new Vector3(20f, 10f, 20f); // Hacemos el trigger GRANDE
                    cp.gameObject.layer = LayerMask.NameToLayer("Default");
                }
            }
        }

        ActualizarUI(); // Actualiza la UI para mostrar "VUELTA 1 / X"
    }

    void Update()
    {
        if (!carreraTerminada)
        {
            tiempoTranscurrido += Time.deltaTime;

            // Cálculos para minutos, segundos, milisegundos
            int minutos = Mathf.FloorToInt(tiempoTranscurrido / 60);
            int segundos = Mathf.FloorToInt(tiempoTranscurrido % 60);
            int milisegundos = Mathf.FloorToInt((tiempoTranscurrido * 100) % 100);

            if (textoTiempo != null)
                textoTiempo.text = string.Format("{0:00}:{1:00}:{2:00}", minutos, segundos, milisegundos);
        }
    }

    // Este método lo llama CheckpointTrigger cuando el auto pasa por un CP
    public void UpdateLastCheckpoint(Transform newCheckpoint)
    {
        if (carreraTerminada) return; // Si la carrera ya terminó, ignorar checkpoints

        int hitIndex = checkpoints.IndexOf(newCheckpoint);

        // LÓGICA DE CIRCUITO:
        // 1. Si cruzamos el checkpoint que esperábamos (el siguiente en la secuencia)
        if (hitIndex == nextCheckpointIndex)
        {
            lastCheckpoint = newCheckpoint;
            nextCheckpointIndex++; // Esperamos el siguiente checkpoint

            // Si llegamos al final de la lista, significa que estamos a punto de cerrar la vuelta (o ya lo hicimos)
            if (nextCheckpointIndex >= checkpoints.Count)
            {
                nextCheckpointIndex = 0; // Reiniciamos el contador para esperar el CP 0 (Meta)
            }

            // CASO ESPECIAL: CRUCE DE META (Checkpoint 0)
            // Se considera "Cruce de Meta" si tocamos el CP 0
            // y ha pasado suficiente tiempo desde el inicio (para evitar doble conteo al arrancar)
            if (hitIndex == 0 && tiempoTranscurrido > 5f)
            {
                CompletarVuelta();
            }
        }
        // 2. Tolerancia a fallos: Si te saltaste UN checkpoint por error (ej. esperabas el 5 y cruzaste el 6)
        else if (hitIndex == nextCheckpointIndex + 1)
        {
            Debug.LogWarning($"¡Te saltaste el CP {nextCheckpointIndex}! Aceptando el {hitIndex}...");
            lastCheckpoint = newCheckpoint;
            nextCheckpointIndex += 2; // Avanzamos 2 pasos para no romper la secuencia
            if (nextCheckpointIndex >= checkpoints.Count)
            {
                nextCheckpointIndex = 0;
            }
        }
        // 3. Si se saltó varios checkpoints o fue al revés, no contamos nada.
        // Opcional: Podrías añadir una penalización aquí.
    }

    void CompletarVuelta()
    {
        vueltaActual++; // Incrementamos la vuelta

        // La carrera termina cuando la vuelta actual es MAYOR que las vueltas totales.
        // Ejemplo: Si vueltasTotales=2, termina cuando vueltaActual pasa a ser 3.
        if (vueltaActual > vueltasTotales)
        {
            TerminarCarrera(); // Llamamos a la función de ganar
        }

        ActualizarUI(); // Actualiza el HUD de vueltas
    }

    void TerminarCarrera()
    {
        carreraTerminada = true;
        vueltaActual = vueltasTotales; // Aseguramos que la UI muestre el número final correcto

        // 1. Mostrar el Panel de Meta
        if (panelMeta != null)
        {
            panelMeta.SetActive(true);

            // Mostrar el tiempo final en el panel
            if (textoTiempoFinal != null)
            {
                textoTiempoFinal.text = "TIEMPO FINAL: " + textoTiempo.text;
            }
        }

        // 2. Detener el juego (pausar la física y el movimiento)
        Time.timeScale = 0f;

        // 3. Desbloquear el cursor del mouse (si estaba oculto en el juego)
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        Debug.Log("¡FELICIDADES! CARRERA COMPLETADA");
    }

    // Actualiza la visualización de vueltas en el HUD
    void ActualizarUI()
    {
        if (textoVueltas != null)
        {
            // Si la carrera ha terminado, mostramos "¡FINAL!"
            if (carreraTerminada)
                textoVueltas.text = "¡FINAL!";
            else
                textoVueltas.text = $"VUELTA {vueltaActual} / {vueltasTotales}";
        }
    }

    // Este método es usado por DetectorAuto para el respawn
    public Transform GetLastCheckpoint()
    {
        return lastCheckpoint;
    }
}
using System.Collections;
using UnityEngine;

public class DetectorAuto : MonoBehaviour
{
    // Variables públicas
    public float respawnDelay = 1.0f; // Retardo de respawn.
    public float dropHeight = 3.0f;   // Altura de caída.

    // VARIABLES INTERNAS
    private int offRoadLayer;
    private bool isRespawning = false;
    private Rigidbody rb;
    private CheckpointManager checkpointManager; // Referencia al nuevo script

    void Start()
    {
        offRoadLayer = LayerMask.NameToLayer("OFF_ROAD");
        rb = GetComponent<Rigidbody>();

        // Busca el gestor de checkpoints en la escena
        checkpointManager = FindObjectOfType<CheckpointManager>();

        if (checkpointManager == null)
        {
            Debug.LogError("Error: Necesitas el script CheckpointManager en la escena.");
        }
    }

    void FixedUpdate()
    {
        if (isRespawning) return;

        RaycastHit hit;
        Vector3 rayStart = transform.position + Vector3.up * 0.5f;
        float rayLength = 2f;
        int layerMask = ~LayerMask.NameToLayer("Ignore Raycast");

        if (Physics.Raycast(rayStart, Vector3.down, out hit, rayLength, layerMask))
        {
            // Detección de peligro (OFF_ROAD)
            if (hit.collider.gameObject.layer == offRoadLayer)
            {
                // Inicia la corrutina de respawn 
                StartCoroutine(RespawnCoroutine());
            }
            // NOTA: Ya no necesitamos guardar la posición aquí, el CheckpointManager se encarga.
        }
    }

    IEnumerator RespawnCoroutine()
    {
        if (checkpointManager == null) yield break; // Evita error si el manager no está

        isRespawning = true;

        // Detener el coche y congelar la física
        if (rb != null)
        {
            rb.velocity = Vector3.zero;
            rb.angularVelocity = Vector3.zero;
        }

        // RETARDO: Esperar
        yield return new WaitForSeconds(respawnDelay);

        // *************************************************************
        // USANDO CHECKPOINT DINÁMICO
        // *************************************************************
        Transform lastCP = checkpointManager.GetLastCheckpoint();

        if (lastCP != null)
        {
            Vector3 finalRespawnPos = lastCP.position + Vector3.up * dropHeight;

            // TELETRANSPORTACIÓN
            transform.position = finalRespawnPos;
            transform.rotation = Quaternion.Euler(0, lastCP.rotation.eulerAngles.y, 0);

            // Esperar dos frames de FixedUpdate para que la física se asiente
            yield return new WaitForFixedUpdate();
            yield return new WaitForFixedUpdate();
        }

        // Reiniciar el estado
        isRespawning = false;
    }
}
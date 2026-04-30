using UnityEngine;

public class CheckpointTrigger : MonoBehaviour
{
    private CheckpointManager manager;

    void Start()
    {
        // Busca el manager al inicio
        manager = FindObjectOfType<CheckpointManager>();
    }

    // Se activa cuando algo con un Rigidbody (el autobús) entra en su BoxCollider
    private void OnTriggerEnter(Collider other)
    {
        // Verifica si el objeto que ha entrado es el Autobus
        if (other.CompareTag("Autobus")) // Asegúrate de que tu Autobus tiene el tag "Autobus"
        {
            if (manager != null)
            {
                // Le dice al manager que actualice el último punto cruzado
                manager.UpdateLastCheckpoint(transform);
            }
        }
    }
}
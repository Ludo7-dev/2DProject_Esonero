using UnityEngine;

public class Checkpoint : MonoBehaviour
{
    private bool isActivated = false;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        // Se il player entra e il checkpoint non è ancora stato attivato
        if (!isActivated && collision.CompareTag("Player"))
        {
            isActivated = true;

            // Aggiorna il punto di respawn nel GameManager con la posizione di questo Empty GameObject
            GameManager.instance.respawnPoint = this.transform;

            Debug.Log("Checkpoint Raggiunto!");

            // feedback visivo qui, tipo accendere una lanternina
        }
    }
}
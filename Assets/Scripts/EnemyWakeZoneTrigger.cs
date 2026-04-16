using UnityEngine;

public class EnemyWakeZoneTrigger : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (!collision.CompareTag("Player")) return;

        EnemyAi enemy = FindFirstObjectByType<EnemyAi>();

        if (enemy != null)
            enemy.StartChasing();
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (!collision.CompareTag("Player")) return;

        EnemyAi enemy = FindFirstObjectByType<EnemyAi>();

        if (enemy != null)
            enemy.StopChasing();
    }
}


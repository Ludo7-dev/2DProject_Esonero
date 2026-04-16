using UnityEngine;

public class DeathZone : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D collision)
    {
        // Player
        PlayerController player = collision.GetComponent<PlayerController>();
        if (player != null)
        {
            //GameManager.instance.RespawnPlayer();
            player.Die();
        }

        // Enemy
        EnemyAi enemy = collision.GetComponent<EnemyAi>();

        if (enemy != null)
        {
            enemy.Die();
        }
    }
}
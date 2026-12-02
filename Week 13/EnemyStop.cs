using UnityEngine;

// I need to create a space where when the player is
// on this space, enemies stop showing up

public class EnemyStop : MonoBehaviour
{
    public SpawnEnemy enemySpawner;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            if (enemySpawner != null)
            {
                enemySpawner.isSpawning = false
            }
        }
    }
}
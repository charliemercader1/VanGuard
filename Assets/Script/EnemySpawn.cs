using UnityEngine;

public class EnemySpawn : MonoBehaviour
{
    public GameObject enemy;
    public Transform[] spawnpoints;

    private bool hasSpawned = false;

    public void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player") && !hasSpawned)
        {
            hasSpawned = true;

            foreach (Transform point in spawnpoints)
            {
                Instantiate(enemy, point.position, point.rotation);
            }
        }
    }
}
using UnityEngine;

public class LootManager : MonoBehaviour
{
    [SerializeField] private GameObject lootPrefab;

    private void OnEnable()
    {
        EventBus.Subscribe<EnemyDestroyEvent>(OnEnemyDestroyed);
    }
    private void OnDisable()
    {
        EventBus.Unsubscribe<EnemyDestroyEvent>(OnEnemyDestroyed);
    }

    private void OnEnemyDestroyed(EnemyDestroyEvent enemyDestroyEvent)
    {
        SpawnLoot(enemyDestroyEvent.Enemy.transform.position);
    }

    private void SpawnLoot(Vector3 position)
    {
        int r = Random.Range(0, 2);
        if (r == 1)
        {
            Instantiate(lootPrefab, position, Quaternion.identity);
        }
    }
}
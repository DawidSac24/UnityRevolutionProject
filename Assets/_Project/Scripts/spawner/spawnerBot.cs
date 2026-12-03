using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

public class spawnerBot : MonoBehaviour
{
    [SerializeField] private int quantity;
    [SerializeField] private GameObject botPrefab;
    [SerializeField] private float spawnRadius = 10f;
    [SerializeField] private List<Transform> allWaypoints = new List<Transform>();
    [SerializeField] private int waypointsPerBot = 10;

    private GameObject bot;

    void Start()
    {
        for (int i = 0; i < quantity; i++)
        {
            SpawnBotOnNavMesh();
        }
    }

    private void SpawnBotOnNavMesh()
    {
        Vector3 randomPoint = transform.position + Random.insideUnitSphere * spawnRadius;

        if (NavMesh.SamplePosition(randomPoint, out NavMeshHit hit, spawnRadius, NavMesh.AllAreas))
        {
            bot = Instantiate(botPrefab, hit.position, Quaternion.identity);

            List<Transform> chosenWaypoints = PickRandomWaypoints(waypointsPerBot);

            // Remplace "EnemyPatrol" par le nom de ton script sur le bot
            if (bot.TryGetComponent<Patrol>(out Patrol patrol))
            {
                // patrol.SetWaypoints(chosenWaypoints);
            }
        }
    }

    private List<Transform> PickRandomWaypoints(int count)
    {
        List<Transform> result = new List<Transform>();
        if (allWaypoints == null || allWaypoints.Count == 0)
        {
            return result;
        }

        // Copie temporaire pour éviter de tirer deux fois le même waypoint pour un même bot
        List<Transform> pool = new List<Transform>(allWaypoints);
        int picks = Mathf.Min(count, pool.Count);

        for (int i = 0; i < picks; i++)
        {
            int index = Random.Range(0, pool.Count);
            result.Add(pool[index]);
            pool.RemoveAt(index);
        }

        return result;
    }
}
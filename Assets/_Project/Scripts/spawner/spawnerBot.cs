using UnityEngine;
using UnityEngine.AI;

public class spawnerBot : MonoBehaviour
{
    [SerializeField] private int quantity;
    [SerializeField] private GameObject botPrefab;
    [SerializeField] private float spawnRadius = 10f;

    private GameObject bot;



    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        for (int i = 0; i < quantity; i++)
        {
            SpawnBotOnNavMesh();
        }
        
    }

    // Update is called once per frame
    private void SpawnBotOnNavMesh()
    {
        // 1. On choisit un point aléatoire autour du spawner
        Vector3 randomPoint = transform.position + Random.insideUnitSphere * spawnRadius;

        // 2. On cherche le point valide le plus proche sur le NavMesh
        if (NavMesh.SamplePosition(randomPoint, out NavMeshHit hit, spawnRadius, NavMesh.AllAreas))
        {
            // 3. On instancie le bot exactement sur ce point valide
             bot = Instantiate(botPrefab, hit.position, Quaternion.identity);
        }
    }
}

using UnityEngine;

public class Spawner : MonoBehaviour
{
    [System.Serializable]
    public struct SpawnableObject
    {
        public GameObject prefab;
        [Range(0f, 1f)]
        public float spawnChance;
    }

    public SpawnableObject[] objects;
    public float minSpawnRate = 1f;
    public float maxSpawnRate = 2f;

    [Header("ZONA 2")]  // objetos zona 2
    public SpawnableObject[] zone2Objects;
    private BackgroundManager backgroundManager;

    private void OnEnable()
    {
        Invoke(nameof(Spawn), Random.Range(minSpawnRate, maxSpawnRate));
    }

    private void OnDisable()
    {
        CancelInvoke();
    }
    private void Start()  // añadido
    {
        backgroundManager = FindFirstObjectByType<BackgroundManager>();
    }

    private void Spawn()
    {
        //añadido
        bool secondZone = backgroundManager != null && backgroundManager.IsSecondZone;   
        SpawnableObject[] currentObjects = secondZone
            ? zone2Objects
            : objects;



        float spawnChance = Random.value;

        foreach (SpawnableObject obj in currentObjects)
        {
            if (spawnChance < obj.spawnChance)
            {
                GameObject obstacle = Instantiate(obj.prefab);
                obstacle.transform.position += transform.position;
                break;
            }

            spawnChance -= obj.spawnChance;
        }

        Invoke(nameof(Spawn), Random.Range(minSpawnRate, maxSpawnRate));
    }

}

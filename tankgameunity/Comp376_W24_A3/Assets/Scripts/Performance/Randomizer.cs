using UnityEngine;

public class Randomizer : MonoBehaviour
{


    public GameObject[] objectsToSpawn; // Array of objects to spawn


    [Header("Clustering Preferences")]
    public GameObject towerPrefab;
    public GameObject tankTrapPrefab;
    public GameObject enemyTankPrefab;
    public GameObject mortarPrefab;

    public Vector3 spawnAreaMin; // Minimum bounds of the spawn area
    public Vector3 spawnAreaMax; // Maximum bounds of the spawn area



    public int initialNumberOfSpawns = 4; // Initial number of times each object should spawn
    public float spawnInterval = 30f; // Time interval to increase difficulty
    public int maxSpawnsPerType = 100; // Limit to prevent infinite spawns
    private int currentNumberOfSpawns;

    public float difficultyIncreaseRate = 1.1f; // Factor by which difficulty is increased
    public float attributeIncreaseRate = 0.1f; // Increment rate for enemy attributes (e.g., health, damage, etc.)
    public float maxSpeedMultiplier = 2.0f; // Maximum allowed speed multiplier
    private float nextDifficultyIncreaseTime;


    public float clusteringProbability = 0.7f; // Probability of clustering behavior (0 to 1)
    public float clusterRadius = 5f; // Radius for clustering behavior

    
    

    

    void Start()
    {
        currentNumberOfSpawns = initialNumberOfSpawns;
        nextDifficultyIncreaseTime = Time.time + spawnInterval;
        SpawnObjects();
    }


    void Update()
    {
        if (Time.time >= nextDifficultyIncreaseTime)
        {
            IncreaseDifficulty();
            nextDifficultyIncreaseTime = Time.time + spawnInterval;
        }
    }


    void SpawnObjects()
    {
        foreach (GameObject objectToSpawn in objectsToSpawn)
        {
            for (int i = 0; i < currentNumberOfSpawns; i++)
            {
                if (Random.value < clusteringProbability)
                {
                    // Clustered spawn
                    Vector3 clusterCenter = GetRandomClusterCenter(objectToSpawn);
                    Vector3 clusteredPosition = clusterCenter + new Vector3(
                        Random.Range(-clusterRadius, clusterRadius),
                        0,
                        Random.Range(-clusterRadius, clusterRadius)
                    );
                    Instantiate(objectToSpawn, clusteredPosition, Quaternion.identity);
                }
                else
                {
                    // Random spawn
                    SpawnObject(objectToSpawn);
                }
            }
        }
    }


    Vector3 GetRandomClusterCenter(GameObject objectToSpawn)
    {
        if (objectToSpawn == tankTrapPrefab)
        {
            return new Vector3(
                Random.Range(spawnAreaMin.x, spawnAreaMax.x),
                0,
                Random.Range(spawnAreaMin.z, spawnAreaMax.z)
            );
        }
        else if (objectToSpawn == enemyTankPrefab || objectToSpawn == mortarPrefab)
        {
            TowerBehavior[] towers = FindObjectsOfType<TowerBehavior>();
            if (towers.Length > 0)
            {
                // Select a random tower for clustering
                return towers[Random.Range(0, towers.Length)].transform.position;
            }
        }
        // Default to a random position if no special case
        return GetRandomSpawnPosition();
    }


    void SpawnObject(GameObject objectToSpawn)
    {
        Vector3 randomPosition = GetRandomSpawnPosition();
        Instantiate(objectToSpawn, randomPosition, Quaternion.identity);
    }


    Vector3 GetRandomSpawnPosition()
    {
        return new Vector3(
            Random.Range(spawnAreaMin.x, spawnAreaMax.x),
            Random.Range(spawnAreaMin.y, spawnAreaMax.y),
            Random.Range(spawnAreaMin.z, spawnAreaMax.z)
        );
    }


    void IncreaseDifficulty()
    {
        currentNumberOfSpawns = Mathf.Min(maxSpawnsPerType, Mathf.CeilToInt(currentNumberOfSpawns * difficultyIncreaseRate));
        ModifyEnemyAttributes();
        SpawnObjects(); // Spawn new objects with updated difficulty
    }


    void ModifyEnemyAttributes()
    {
        EnemyTank[] enemyTanks = FindObjectsOfType<EnemyTank>();
        foreach (EnemyTank tank in enemyTanks)
        {
            tank.maxHealth += tank.maxHealth * attributeIncreaseRate;
            tank.TakeDamage(0); // Update health display
            tank.launchSpeed = Mathf.Min(tank.launchSpeed * (1 + attributeIncreaseRate), tank.launchSpeed * maxSpeedMultiplier);
        }

        Mortar[] mortars = FindObjectsOfType<Mortar>();
        foreach (Mortar mortar in mortars)
        {
            mortar.maxHealth += mortar.maxHealth * attributeIncreaseRate;
            mortar.TakeDamage(0); // Update health display
            mortar.baseDamage += Mathf.CeilToInt(mortar.baseDamage * attributeIncreaseRate);
        }

        TowerBehavior[] towers = FindObjectsOfType<TowerBehavior>();
        foreach (TowerBehavior tower in towers)
        {
            tower.maxHealth += tower.maxHealth * attributeIncreaseRate;
            tower.TakeDamage(0); // Update health display
            tower.damageBoost += tower.damageBoost * attributeIncreaseRate;
        }

        TankTrap[] tankTraps = FindObjectsOfType<TankTrap>();
        foreach (TankTrap trap in tankTraps)
        {
            trap.baseDamage += Mathf.CeilToInt(trap.baseDamage * attributeIncreaseRate);
        }
    }


}

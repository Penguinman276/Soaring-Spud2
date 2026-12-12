using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    [Header("Enemy")]
    public GameObject enemyPrefab;
    public Transform player;
    public PlayerControls playerControls;

    [Header("Spawning")]
    public float spawnRadius = 500f;
    public float minSpawnDistance = 500f;
    public GameObject distrack;
    public distancetracker distracker;
    public float spawnHeight = 200f;
    public float spawnInterval = 10f;
    public int maxEnemies = 1;
    
    private int activeEnemies;

    bool enemySpawned;
    void Start()
    {
        StartCoroutine(SpawnEnemies());
        GameObject distrack = GameObject.FindGameObjectWithTag("distrack");
        distracker = distrack.GetComponent<distancetracker>();
    }

    IEnumerator SpawnEnemies()
    {
        while (true)
        {
            if (activeEnemies < maxEnemies && distracker.distancefromstart >= minSpawnDistance)
            {
                SpawnEnemy();
                enemySpawned = true;
            }

            yield return new WaitForSeconds(spawnInterval);
        }
    }

    void SpawnEnemy()
    {
        if (player == null || enemyPrefab == null)
            return;
        
        // Pick a random direction around the player
        Vector3 direction = Random.onUnitSphere;

        // Keep spawning positions above the ground
        direction.y = Mathf.Abs(direction.y);

        float distance = Random.Range(
            minSpawnDistance,
            spawnRadius
        );

        Vector3 spawnPosition =
            player.position + direction.normalized * distance;

        spawnPosition.y += spawnHeight;

        // Face the enemy toward the player
        Vector3 lookDirection =
            player.position - spawnPosition;

        Quaternion spawnRotation =
            Quaternion.LookRotation(lookDirection);
       
        GameObject enemy = Instantiate(
            enemyPrefab,
            spawnPosition,
            spawnRotation
        );

        activeEnemies++;

        // Detect when the enemy is destroyed
        EnemyCounter counter =
            enemy.AddComponent<EnemyCounter>();

        counter.spawner = this;
    }

    public void EnemyDestroyed()
    {
        activeEnemies--;
    }

    private void Update()
    {
        if (playerControls.gamestart == false)
        {
            maxEnemies = 0;
        } else
        {
            maxEnemies = 1;
        }
    }
}








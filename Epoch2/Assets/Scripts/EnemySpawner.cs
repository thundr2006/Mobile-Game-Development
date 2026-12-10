using UnityEngine;
using System.Collections; using System.Collections.Generic; 

public class EnemySpawner : MonoBehaviour
{
    [HideInInspector] public List<GameObject> currentSpawned; // actually instantiated
    public List<GameObject> spawnOrder; // connects to prefabs
    public int spawnCap = 10;
    public float spawnDelay = 1f;

    public void Start() {
        //start spawn loop
        StartCoroutine(SpawnLoop());
    }

    public IEnumerator SpawnLoop() {
        yield return new WaitForSeconds(spawnDelay);
        AttemptSpawnEnemy();
        StartCoroutine(SpawnLoop());
    }

    public void AttemptSpawnEnemy() {
        if (spawnOrder.Count == 0) { // no more enemies to spawn!
            if (currentSpawned.Count != 0) return; // still more enemies exist!
            LevelManager.current.NextLevel(); // no more enemies, next level!
            return;
        }
        if (currentSpawned.Count == spawnCap) return; // hit the spawn cap, return!
        GameObject Enemy = Instantiate(spawnOrder[0], new Vector3(Random.Range(-2f, 2f),Random.Range(-2f, 2f),35f), Quaternion.identity);
        currentSpawned.Add(Enemy);
        spawnOrder.RemoveAt(0);
    }
}

using UnityEngine;
using System.Collections.Generic;

public class Spawner : MonoBehaviour
{
    public GameObject enemyPrefab;

    Queue<GameObject> enemyQueue = new Queue<GameObject>();
 

    void Start()
    {
        InvokeRepeating("SpawnEnemy", 1f, 3f);
    }

    void SpawnEnemy()
    {
       

        if (enemyQueue.Count < 5)
        {
            Vector3 pos = new Vector3(Random.Range(-10, 10), 1, Random.Range(-10, 10));

            GameObject enemy = Instantiate(enemyPrefab, pos, Quaternion.identity);

            enemyQueue.Enqueue(enemy);  
        }
        else
        {
            GameObject enemy = enemyQueue.Dequeue();
            Destroy(enemy);
        }
    }
}
using UnityEngine;


public class BulletManager : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }
    private void OnCollisionEnter(Collision collision)
    {
        SpawnEnemy(collision.gameObject);   
    }

    void SpawnEnemy(GameObject enemy)
    {
        if(enemy.tag != "Enemy")
            return;
        enemy.transform.position = new Vector3(Random.Range(-4.5f, 4.5f), 0.6f, Random.Range(-3.5f, 4.5f));
        Destroy(gameObject);
    }

    void OnBecameInvisible()
    {
        Destroy(gameObject);
    }
    // Update is called once per frame
    void Update()
    {
        
    }
}

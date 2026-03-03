using NUnit.Framework.Constraints;
using UnityEngine;

public class Enemy : MonoBehaviour
{
    public int health = 3;
    Transform player;

    void Start()
    {
        player = GameObject.FindWithTag("Player").transform;
    }

    void Update()
    {
        if (player != null)
        {
            transform.LookAt(player);
            transform.Translate(Vector3.forward * 3f * Time.deltaTime);
        }
    }

    public void TakeDamage(int damage)
    {
        health -= damage;

        Material mat = GetComponent<Renderer>().material;
        if (health == 1)
        {
            mat.color = Color.red;
        }
        else if (health == 2)
        {
            mat.color = Color.darkRed;
        }
        else
        {
            mat.color = Color.green;
        }

        if (health <= 0)
        {
            GameManager.Instance.AddScore(10);
            Destroy(gameObject);
        }
    }
}
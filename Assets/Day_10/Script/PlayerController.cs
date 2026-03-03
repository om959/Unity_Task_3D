using TMPro;
using UnityEngine;

public class PlayerController : MonoBehaviour
{
    public float speed;
    public GameObject bulletPrefab;
    public Transform firePoint;

    public TextMeshProUGUI scoreText;

    //string plyerName = "Robot";
    //int[] level = { 1, 2, 3};

    Rigidbody rd;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rd = GetComponent<Rigidbody>();
    }

    // Update is called once per frame
    void Update()
    {
        if(transform.position.y < -1)
        {
            GameManager.Instance.GameOver();
        }
        Move();
        Shoot();
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.tag == "Enemy")
        {
            GameManager.Instance.GameOver();
        }
    }

    private void Move()
    {
        float Xaxis = Input.GetAxis("Horizontal");
        float Yaxis = Input.GetAxis("Vertical");

        Vector3 move = new Vector3(Xaxis, 0, Yaxis);
        rd.MovePosition(transform.position + move * speed * Time.deltaTime);
    }
    void Shoot()
    {
        if (Input.GetKeyDown(KeyCode.Space))
        {
            scoreText.text = "Score: " + GameManager.Instance.scoreCounter.ToString();
            Instantiate(bulletPrefab, firePoint.position, firePoint.rotation);
        }
    }
}


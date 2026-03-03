using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    public float speed = 5f;

    public GameObject bulletPrefab, enemyPrefab;
    public Transform firePoint;

    public float jumpForce = 5f;

    Rigidbody playerRD;
    bool isGrounded;

    public LineRenderer laser;
    public float laserDistance = 100f;

    void Start()
    {
        playerRD = GetComponent<Rigidbody>();
        laser = GetComponent<LineRenderer>();
        Instantiate(enemyPrefab, new Vector3(Random.Range(-4.5f,4.5f),0.6f, Random.Range(-3.5f, 4.5f)), Quaternion.identity);
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.tag == "Ground")
        {
            isGrounded = true;
        }
    }


    void Update()
    {
        if (transform.position.y < 0)
        {
            transform.position = new Vector3(0, 0.3f,0);
        }

        Ray ray = new Ray(firePoint.position, firePoint.forward);
        RaycastHit hit;
       
        if (Physics.Raycast(ray, out hit, laserDistance))
        {
            if (hit.collider.gameObject.tag == "Enemy")
            {
                laser.enabled = true;
                laser.SetPosition(0, firePoint.position);
                laser.SetPosition(1, hit.point);
            }
        }
        else
        {
            laser.enabled = false;
        }


        float Xaxis = Input.GetAxis("Horizontal");
        float Yaxis = Input.GetAxis("Vertical");

        Vector3 move = new Vector3(Xaxis, 0, Yaxis);
        transform.Translate(move * speed * Time.deltaTime);

        if (Input.GetMouseButtonDown(0))
        {
            Shoot();
        }

        if(Input.GetKeyDown(KeyCode.Space) && isGrounded)
        {
            playerRD.AddForce(Vector3.up * jumpForce, ForceMode.Impulse);
            isGrounded = false;
        }
    }
    //private void OnCollisionExit(Collision collision)
    //{
    //    if (collision.gameObject.tag == "Ground")
    //    {
    //        isGrounded = false;
    //    }
    //}


    void Shoot()
    {
       
        
            GameObject bullet = Instantiate(bulletPrefab, firePoint.position, firePoint.rotation);
            Rigidbody rb = bullet.GetComponent<Rigidbody>();
            rb.linearVelocity = firePoint.forward * 15f;
        

    }
}
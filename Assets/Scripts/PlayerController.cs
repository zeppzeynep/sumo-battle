using UnityEngine;

public class PlayerController : MonoBehaviour
{
    public float powerupForce = 15.0f;
    public bool hasPowerup= false;
    private GameObject focal;
    private Rigidbody playerRb;
    private float speed = 5.0f;

    void Start()
    {
        focal = GameObject.Find("Focal Point");
        playerRb = GetComponent<Rigidbody>();
    }

    // Update is called once per frame
    void Update()
    {
        float verticalInput = Input.GetAxis("Vertical");
        playerRb.AddForce(focal.transform.forward*speed*verticalInput);
        
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Powerup"))
        {
            Destroy(other.gameObject);
            hasPowerup = true;
        }
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Enemy") && hasPowerup)
        {
            Rigidbody enemyRb = collision.gameObject.GetComponent<Rigidbody>();
            Vector3 awayFromPlayer = collision.gameObject.transform.position-transform.position;
            enemyRb.AddForce(awayFromPlayer*powerupForce, ForceMode.Impulse);
            Debug.Log("Collided with" +  collision.gameObject.name + "with powerup set to" + hasPowerup);
        }
    }
}

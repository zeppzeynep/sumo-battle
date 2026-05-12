using UnityEngine;
using System.Collections;

public class PlayerController : MonoBehaviour
{
    public int enemyCount;
    public GameObject powerupIndicator;
    private Vector3 indicatorOffset= new Vector3(0, -0.2f, 0);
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

    void Update()
    {
        enemyCount = FindObjectsByType<Enemy>(FindObjectsSortMode.None).Length;
        powerupIndicator.transform.position = (transform.position) + indicatorOffset;
        float verticalInput = Input.GetAxis("Vertical");
        playerRb.AddForce(focal.transform.forward*speed*verticalInput);
        
    }


    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Powerup"))
        {
            Destroy(other.gameObject);
            hasPowerup = true;
            powerupIndicator.gameObject.SetActive(true);
        }
    }
    
    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Enemy") && hasPowerup)
        {
            Rigidbody enemyRb = collision.gameObject.GetComponent<Rigidbody>();
            Vector3 awayFromPlayer = collision.gameObject.transform.position-transform.position;
            enemyRb.AddForce(awayFromPlayer*powerupForce, ForceMode.Impulse);
            Debug.Log("Collided with" + collision.gameObject.name + "with powerup set to" + hasPowerup);
            StartCoroutine(PowerupCountdownRoutine());
        }
    }
   
    IEnumerator PowerupCountdownRoutine()
    {
        yield return new WaitForSeconds(7);
        hasPowerup = false;
        powerupIndicator.gameObject.SetActive(false);

    }
}

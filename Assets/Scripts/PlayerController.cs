using UnityEngine;

public class PlayerController : MonoBehaviour
{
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
            Debug.Log("Collided with" +  collision.gameObject.name + "with powerup set to" + hasPowerup);
        }
    }
}

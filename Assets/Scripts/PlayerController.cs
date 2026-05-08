using UnityEngine;

public class PlayerController : MonoBehaviour
{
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
}

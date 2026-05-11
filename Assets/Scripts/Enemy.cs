using UnityEngine;

public class Enemy : MonoBehaviour
{
    public float speed=2.5f;
    private Rigidbody enemyRb;
    private GameObject player;

    void Start()
    {
        enemyRb = GetComponent<Rigidbody>();
        player = GameObject.Find("Player");

        if (player == null)
        {
            Debug.Log("PLAYER BULUNAMADI");
        }
        else
        {
            Debug.Log("PLAYER BULUNDU");
        }
    }

    // Update is called once per frame
    void Update()
    {
        Vector3 lookDirection = (player.transform.position - transform.position).normalized;
        enemyRb.AddForce(lookDirection * speed);

    }
}

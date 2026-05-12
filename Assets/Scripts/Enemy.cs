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
    }


    void Update()
    {
        Vector3 lookDirection = (player.transform.position - transform.position).normalized;
        enemyRb.AddForce(lookDirection * speed);
        DestroyIfFall();
    }

    private void DestroyIfFall()
    {
        if (transform.position.y < -5)
        {
            Destroy(gameObject);
        }
    }
}

using UnityEngine;

public class Enemy : MonoBehaviour
{
    public float speed = 3f;
    private Rigidbody rb;
    private GameObject player;

    public bool isStunned = false;

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
        player =  GameObject.Find("Player");
    }
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
        if (isStunned) return;

        Vector3 dir = player.transform.position - transform.position;
        dir.Normalize();
        rb.AddForce(dir * speed);
    }
}

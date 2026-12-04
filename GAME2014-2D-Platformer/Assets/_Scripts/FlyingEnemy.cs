using Unity.VisualScripting;
using UnityEngine;

public class FlyingEnemy : MonoBehaviour
{

    public float horizontalForce = 500f;

    private Rigidbody2D rb;
    private Animator animator;
    private SpriteRenderer sr;

    private Vector3 direction;

    private Transform playerPos;

    private bool isFolowing = false;

    public float maxSpeed = 50;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        sr = GetComponent<SpriteRenderer>();
        animator = GetComponent<Animator>();
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        playerPos = FindAnyObjectByType<PlayerBehaviour>().gameObject.transform;
    }

    private void FixedUpdate()
    {
        Move();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void PlayerDirection()
    {
        direction = (transform.position - playerPos.position).normalized;
    }

    private void Move()
    {
        if (isFolowing)
        {
            rb.AddForce(-direction * horizontalForce * Time.deltaTime);
            if(rb.linearVelocity.magnitude > maxSpeed)
            {
                rb.linearVelocity = rb.linearVelocity.normalized * maxSpeed;
            }
        }
        
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.name == "Player")
        {
            isFolowing = true;
        }
    }
    private void OnTriggerStay2D(Collider2D collision)
    {
        if (collision.name == "Player")
        {
            PlayerDirection();
        }
        
    }
    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.name == "Player")
        {
            isFolowing = false;
        }
    }
}

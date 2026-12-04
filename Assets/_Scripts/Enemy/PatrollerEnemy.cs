using System;
using Unity.VisualScripting;
using UnityEngine;

public class PatrollerEnemy : BaseEnemy
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created\
    Transform t;
    [SerializeField] float dt, interval;
    Vector3 movement;
    const string WallTag = "Wall", EnemyTag = "Enemy";
    void Awake()
    {
        //just initiate the movement so it moves right away
        movement = new Vector3(UnityEngine.Random.Range(-1f, 1f), 0f, UnityEngine.Random.Range(-1f, 1f));
        MovementSpeed = UnityEngine.Random.Range(4.5f, 6f);
        health = UnityEngine.Random.Range(1, 3);
        damage = UnityEngine.Random.Range(1, 4);
        transform.position = new Vector3(UnityEngine.Random.Range(-30f, 30f), 0.5f, UnityEngine.Random.Range(-30f, 30f));
        interval = UnityEngine.Random.Range(0.2f, 1.25f);
        //i HOPE this checks if its too close and then moves it
        //middle point is (0f, 0.5f, 0f)
        while (Vector3.Distance(transform.position, middlePoint) < 8f)
        {
            //basically we just gonna repeat it until it gets out of the center point... XDA
            moveAwayFromCenter();
        }
    }
    void moveAwayFromCenter()
    {
        Vector3 away = new Vector3(UnityEngine.Random.Range(-1f, 1f), 0f, UnityEngine.Random.Range(-1f, 1f));
        //they said math was useless, but here i am, using highschool math.
        //anyway this just checks if its pointing toawrds the middle and then flips the vector if it is
        if (Vector3.Dot(away, middlePoint) > 0f)
        {
            away *= -1;
        }
        transform.position += away;
    }
    void Start()
    {
        rb = GetComponent<Rigidbody>();
        gameManager = FindFirstObjectByType<GameManager>();
    }
    public PatrollerEnemy(float moveSpeed, int health, int damage) : base(moveSpeed, health, damage) { } //why do i need ts?
    void FixedUpdate()
    {
        //ok we now do stuff
        dt += Time.deltaTime;
        if (dt >= interval)
        {
            //this should give us an infinite range of where the new enemy can go
            dt = 0f;
            movement = new Vector3(UnityEngine.Random.Range(-1f, 1f), 0f, UnityEngine.Random.Range(-1f, 1f));
        }
        rb.linearVelocity = movement.normalized * MovementSpeed;
    }
    private void OnCollisionEnter(Collision collision)
    {
        //basically if it's the wall it flips directions
        if (collision.gameObject.CompareTag(WallTag) || collision.gameObject.CompareTag(EnemyTag))
        {
            movement *= -1;
        }
    }
}

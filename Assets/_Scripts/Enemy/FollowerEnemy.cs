using System;
using Unity.VisualScripting;
using UnityEngine;

/*
 * this one is chaser enemy by the way, under a different name 
*/

public class FollowerEnemy : BaseEnemy
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created\
    Transform t, target;
    Vector3 movement;
    void Awake()
    {
        //pasted the check here :P
        //middle point is (0f, 0.5f, 0f)
        MovementSpeed = UnityEngine.Random.Range(2.5f, 4f);
        health = UnityEngine.Random.Range(1, 3);
        damage = 1;
        transform.position = new Vector3(UnityEngine.Random.Range(-30f, 30f), 0.5f, UnityEngine.Random.Range(-30f, 30f));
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
        player = FindFirstObjectByType<PlayerMovement>();
        gameManager = FindFirstObjectByType<GameManager>();
        t = GetComponent<Transform>();
        //ok it has to be here
        target = player.gameObject.GetComponent<Transform>();
        rb = GetComponent<Rigidbody>();
    }

    public FollowerEnemy(float moveSpeed, int health, int damage) : base(moveSpeed, health, damage) { } //why do i need ts?
    void FixedUpdate()
    {
        //ok we now do stuff
        movement = target.position - t.position;
        movement.y = 0f;
        rb.linearVelocity = movement.normalized * MovementSpeed;
    }
}

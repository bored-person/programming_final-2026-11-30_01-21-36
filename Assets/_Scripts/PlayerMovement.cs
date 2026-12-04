using JetBrains.Annotations;
using System;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    Rigidbody rb;
    Vector3 movement, shootTowards;
    [SerializeField] float speed;
    [SerializeField] GameObject projectilePrefab;
    [SerializeField] int health;

    //if we ever want to make something like a health restoring powerup...
    [SerializeField] int maxHealth;

    //uhhh i guess ill make it kinda like cuphead or smth? it's gonna shoot wherever you walk towards i guess
    [SerializeField] float projectileCooldown;
    float timeUntilCanShoot;

    //this means like you cant take damage after taking damage if that makes sense
    [SerializeField] float damageTakenCooldown;

    //so this one and timeUntilCanShoot are the actual cooldowns and once they are zero or below that means the player is ready to fire or take damage
    float timeUntilCanTakeDMG;
    const string EnemyTag = "Enemy";

    [SerializeField] TextMeshProUGUI healthText;
    GameManager gameManager;
    GameOverScreen gameOverScreenScript;


    void Start()
    {
        gameOverScreenScript = FindFirstObjectByType<GameOverScreen>();
        gameManager = FindFirstObjectByType<GameManager>();
        rb = GetComponent<Rigidbody>();

        //we update the health text because we want the code to be more flexible and we want the health to initially change based on how high the player's health is
        UpdateHealthText();
    }

    // Update is called once per frame
    void Update()
    {
        timeUntilCanShoot -= Time.deltaTime;
        if (timeUntilCanShoot <= 0 && Keyboard.current.spaceKey.isPressed)
        {
            FireProjectile();
            timeUntilCanShoot = projectileCooldown;
        }
        //these are fine if negative, they are just for internal checks
        timeUntilCanTakeDMG -= Time.deltaTime;
    }
    void FixedUpdate()
    {
        //wow....
        movement = new Vector3(Input.GetAxisRaw("Horizontal"), 0f, Input.GetAxisRaw("Vertical"));

        //make sure we normalize ts!!!
        if (movement.magnitude > 0f)
        {
            shootTowards = movement;
        }
        rb.linearVelocity = movement.normalized * speed;
    }

    void FireProjectile()
    {
        Vector3 spawnPos = transform.position;
        //i want the y to be only 0.5
        spawnPos.y = 0.5f;
        GameObject p = Instantiate(projectilePrefab, spawnPos, Quaternion.identity);
        p.AddComponent<PlayerProjectile>();

        //basically shoot towards is updatd if the movement magnitude is greator than 0 and should allow us to keep shooting where we were aiming at previously
        p.GetComponent<PlayerProjectile>().SetDirection(shootTowards);
    }
    public void TakeDamage()
    {
        //this checks if the player is not on damage immunity and returns immediately if they are
        if (timeUntilCanTakeDMG > 0f) return;
        health -= 1;
        if (health <= 0)
        {
            //get score info then pass it along to EndGame of game over screen
            int[] scoreInfo = gameManager.GetScoreInfo();
            gameOverScreenScript.EndGame(false, scoreInfo[0], scoreInfo[1]);
        }
        //this runs only if the player does not die
        UpdateHealthText();
        timeUntilCanTakeDMG = damageTakenCooldown;
    }
    void UpdateHealthText()
    {
        healthText.text = $"{health}/{maxHealth}";
    }
    //for enemy, this is constant whereas OnCollisionEnter activates only once and we want it to be constant
    private void OnCollisionStay(Collision collision)
    {
        //continously take damage
        if (collision.gameObject.CompareTag(EnemyTag))
        {
            TakeDamage();
        }
    }
}

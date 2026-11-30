using UnityEngine;

public class BaseEnemy : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    const string ProjectileTag = "Projectile;";
    public float MovementSpeed;
    public int health;
    public int damage;
    //ok so middle point is for checking if the enemy is too close to the player when spawning into the game
    public Vector3 middlePoint { get; private set; } = new Vector3(0f, 0.5f, 0f);
    public Rigidbody rb;
    //this reminds me of java YAYYYYYYY I LOVE JAVA OH MY GOD AJGJDSGHJSBUGKJHSFHKBGF
    public BaseEnemy(float moveSpeed, int health, int damage)
    {
        this.health = health;
        this.MovementSpeed = moveSpeed;
        this.damage = damage;
    }
    //default constructor with very placeholder default stuff
    public BaseEnemy()
    {
        this.health = 1;
        this.MovementSpeed = 2f;
        this.damage = 1;
    }
    //checks if the enemy gets shot
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag(ProjectileTag))
        {
            TakeDamage();
            //destroy the bullet too
            Destroy(other.gameObject);
        }
    }
    void TakeDamage()
    {
        health -= 1;
        if (health == 0)
        {
            //we dont want to have it still in the list
            FindFirstObjectByType<GameManager>().RemoveEnemyFromList(this);
            Destroy(gameObject);
        }
    }
}

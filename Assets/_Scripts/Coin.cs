using UnityEngine;

public class Coin : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    float spinSpeed = 45f;
    int value;
    const string PlayerTag = "Player";
    // Update is called once per frame
    void Awake()
    {
        transform.position = new Vector3(UnityEngine.Random.Range(-30f, 30f), 1f, UnityEngine.Random.Range(-30f, 30f));
        //random value
        value = UnityEngine.Random.Range(1, 3);
        while (Vector3.Distance(transform.position, Vector3.up) < 6f)
        {
            //basically we just gonna repeat it until it gets out of the center point... XD
            moveAwayFromCenter();
        }
        //wowwwww
        FindFirstObjectByType<GameManager>().AddToMaxScore(value);
    }
    void moveAwayFromCenter()
    {
        //generate random vector
        Vector3 away = new Vector3(UnityEngine.Random.Range(-1f, 1f), 0f, UnityEngine.Random.Range(-1f, 1f));
        //they said math was useless, but here i am, using highschool math.
        //anyway this just checks if its pointing toawrds the middle and then flips the vector if it is
        if (Vector3.Dot(away, Vector3.up) > 0f)
        {
            away *= -1;
        }
        transform.position += away;
    }
    void Update()
    {
        //it that ez...
        //rotates the coin with cool spinny animation :D
        transform.Rotate(new Vector3(0f, 0f, spinSpeed * Time.deltaTime));
    }
    private void OnTriggerEnter(Collider other)
    {
        if (other.tag == PlayerTag)
        {
            //basically if the coin collides with the player, we remove the coin from the game manager's list, add the coin's value to the game manager and destroy the coin
            FindFirstObjectByType<GameManager>().RemoveCoinFromList(this);
            FindFirstObjectByType<GameManager>().AddScore(value);
            Destroy(gameObject);
        }
    }
}

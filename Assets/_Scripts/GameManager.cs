using NUnit.Framework;
using System;
using TMPro;
using UnityEngine;
using System.Collections.Generic; 
public class GameManager : MonoBehaviour
{
    [SerializeField] int score;
    [SerializeField] int maxScore;
    [SerializeField] List<GameObject> enemies, coins;
    [SerializeField] TextMeshProUGUI playerScoreText;
    [SerializeField] GameObject patrollerPrefab, followerPrefab, coinPrefab;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    //so instead of instantiating prefabs that are ready made, ill instantiate them and THEN add the component
    void Start()
    {
        StartGame();
    }

    // Update is called once per frame
    void StartGame()
    {
        //we want a certain number of each enemy, so ill have to do like 3 for loops :D
        int Patrollers, Followers, Coins;

        //we get random numbers per enemy
        Patrollers = UnityEngine.Random.Range(20, 25);
        Followers = UnityEngine.Random.Range(2, 3);
        Coins = UnityEngine.Random.Range(20, 30);

        //three for loops ;-;
        //all make different things to make the game
        for (int i = 0; i < Patrollers; i++)
        {
            MakePatroller();
            Debug.Log($"Patroller {i}");
        }
        for (int i = 0; i < Followers; i++)
        {
            MakeFollower();
            Debug.Log($"Follower {i}");
        }
        //initializing max score
        maxScore = 0;
        for (int i = 0; i < Coins; i++)
        {
            MakeCoin();
            Debug.Log($"Coin {i}");
        }
        playerScoreText.text = $"{score}/{maxScore}";
    }
    void MakePatroller()
    {
        //copSONo rickey
        //the class handles position :P
        GameObject p = Instantiate(patrollerPrefab, transform.position, Quaternion.identity);
        //it can do THIS
        p.AddComponent<PatrollerEnemy>();
        enemies.Add(p);
    }
    void MakeFollower()
    {
        //man i wish i could reuse this code easily...
        //i mean i COULD but it gets messy
        //infact, all the classes handle their own position
        GameObject f = Instantiate(followerPrefab, transform.position, Quaternion.identity);
        f.AddComponent<FollowerEnemy>();
        enemies.Add(f);
    }
    void MakeCoin()
    {
        //you're the issue... coins man.
        //this class infact also handles its own position, but requires it's own rotation
        GameObject c = Instantiate(coinPrefab, transform.position, Quaternion.Euler(90f, 0f, 0f));
        c.AddComponent<Coin>();
        coins.Add(c);
    }

    public int[] GetScoreInfo()
    {
        //basically we just make a nice way to return the score and max score because im lazy
        int[] scoreInfo = new int[2];
        scoreInfo[0] = score;
        scoreInfo[1] = maxScore;
        return scoreInfo;
    }
    public void AddScore(int value)
    {
        //java ahhh code
        score += value;
        //temp i guess
        playerScoreText.text = $"{score}/{maxScore}";
        //hear me out
        if (score >= maxScore)
        {
            GameObject.FindFirstObjectByType<GameOverScreen>().EndGame(true, score, maxScore);
        }
    }

    public void DestroyAllObjectInLists()
    {
        foreach (GameObject g in enemies)
        {
            //rip all enemies
            Destroy(g);
        }
        foreach (GameObject c in coins)
        {
            //rip all coins
            Destroy(c);
        }
        //so this is why we store them in lists
    }
    public void AddToMaxScore(int value)
    {
        //its kinda the same as above but changes the max score, used for initializing the game
        maxScore += value;
        playerScoreText.text = $"{score}/{maxScore}";
    }
    //testing something
    public void RemoveCoinFromList(Coin coin)
    {
        //testing
        //it works
        coins.Remove(coin.gameObject);
    }
    public void RemoveEnemyFromList(BaseEnemy enemy)
    {
        enemies.Remove(enemy.gameObject);
    }
}

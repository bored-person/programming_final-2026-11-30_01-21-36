using System;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameOverScreen : MonoBehaviour
{
    [SerializeField] TextMeshProUGUI gameOverText;

    //this one holds the entire game so i can deactivate it at will
    [SerializeField] GameObject gameHolderObject;

    //this one is for the game over screen
    [SerializeField] GameObject gameOverHolderObject;
    GameManager gameManager;
    private void Start()
    {
        gameManager = GameObject.FindFirstObjectByType<GameManager>();
    }
    public void EndGame(bool hasWon, int finalScore, int maxScore)
    {
        //yayyyyyyyyy
        //basic stuff, we stored the entire game into an object and the menu into another
        gameManager.DestroyAllObjectInLists();
        gameHolderObject.SetActive(false);
        gameOverHolderObject.SetActive(true);
        if (hasWon)
        {
            gameOverText.text = "You Win!";
        }
        else
        {
            gameOverText.text = "You Lose!";
        }
        //easier to think of it like this :P
        gameOverText.text += $"\n\nFinal Score:\n{finalScore}/{maxScore}";
        //yeah that all we need to do
    }
    public void RestartGame()
    {
        //...pretty obvious what it does i hope? just loads this scene again
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}

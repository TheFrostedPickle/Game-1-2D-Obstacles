using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class GameManager : MonoBehaviour
{

    public SpawnMeteors spawnMeteors;

    public int score = 0;

    // Text UI
    public TextMeshProUGUI scoreText;
    public TextMeshProUGUI endScoreText;
    public TextMeshProUGUI highScoreText;

    // The UI displayed once the game ends
    public GameObject endUI;

    void Start()
    {
        // Disables the end of game UI so it doesn't appear at the start of the game
        endUI.SetActive(false);

        UpdateScoreUI();
    }

    // Adds an amount to the current score
    public void AddScore(int newScore)
    {
        score += newScore;

        UpdateScoreUI();
    }

    // Sets the score counter text to the current score
    private void UpdateScoreUI()
    {
        scoreText.text = "Score: " + score.ToString();
    }

    public void RestartGame()
    {
        // Reloads the current scene
        SceneManager.LoadScene(0);
    }

    public void ResetHighscore()
    {
        // Sets the highscore to 0
        PlayerPrefs.SetInt("Highscore", 0);
        PlayerPrefs.Save();

        // Updates the highscore text to the saved highscore
        highScoreText.text = "Highscore: " + PlayerPrefs.GetInt("Highscore", 0);
    }

    public void EndGame()
    {
        // Gets an array of all the Meteors that are in our scene
        Meteor[] meteors = FindObjectsOfType<Meteor>();

        // Disables the meteors from being able to spawn
        spawnMeteors.canSpawnMeteors = false;

        // Destroy all Meteors
        foreach (Meteor meteor in meteors)
        {
            Destroy(meteor.gameObject);
        }

        // If the current score is above the highscore, then make the current score the highscore
        if (score > PlayerPrefs.GetInt("Highscore", 0))
        {
            // Uses Unity's built in 'PlayerPrefs' to set and save the highscore
            // Using this makes the highscore not reset once "closing" the application
            PlayerPrefs.SetInt("Highscore", score);
            PlayerPrefs.Save();
        }

        // Set the End UI active, and correctly display scores onto text
        endUI.SetActive(true);
        endScoreText.text = "Score: " + score.ToString();
        highScoreText.text = "Highscore: " + PlayerPrefs.GetInt("Highscore", 0).ToString();
    }
}

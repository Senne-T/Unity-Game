using UnityEngine;
using TMPro;

public class ScoreScript : MonoBehaviour
{
    public TMP_Text scoreText;
    public TMP_Text highscoreText;
    public Rigidbody2D rb;

    private float startY;
    private int score = 0;
    private int highscore = 0;

    private void Start()
    {
        startY = rb.position.y;

        highscore = PlayerPrefs.GetInt("Highscore", 0);

        if (highscoreText != null)
        {
            highscoreText.text = "Highscore: " + highscore.ToString();
        }
    }

    private void Update()
    {
        float distanceTravelled = rb.position.y - startY;

        int newScore = (int)(distanceTravelled * 10);

        if (newScore > score)
        {
            score = newScore;
            scoreText.text = "Score: " + score.ToString();

            PlayerPrefs.SetInt("Score", score);
            PlayerPrefs.Save();

            if (score > highscore)
            {
                highscore = score;
                PlayerPrefs.SetInt("Highscore", highscore);
                PlayerPrefs.Save();

                if (highscoreText != null)
                    highscoreText.text = "Highscore: " + highscore.ToString();
            }
        }
    }
}

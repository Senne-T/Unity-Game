using TMPro;
using UnityEngine;

public class GetScoreText : MonoBehaviour
{
    public TMP_Text scoreText;

    private int score = 0;

    private void Start()
    {
        score = PlayerPrefs.GetInt("Score", 0);
        scoreText.text = "Score: " + score.ToString();
    }
}

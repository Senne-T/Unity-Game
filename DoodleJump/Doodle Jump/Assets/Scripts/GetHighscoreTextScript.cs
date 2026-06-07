using TMPro;
using UnityEngine;

public class GetHighscoreTextScript : MonoBehaviour
{
    public TMP_Text highscoreText;

    private int highscore = 0;

    private void Start()
    {
        highscore = PlayerPrefs.GetInt("Highscore", 0);
        highscoreText.text = "Highscore: " + highscore.ToString();
    }
}

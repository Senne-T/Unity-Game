using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MainMenuScript : MonoBehaviour
{
    public Image difficultyButtonImage;
    public Sprite easyButton;
    public Sprite hardButton;

    private bool isEasy = true;

    public void PlayGame()
    {
        SceneManager.LoadScene(1);
    }

    public void ChangeDifficulty()
    {
        isEasy = !isEasy;

        if (isEasy)
        {
            difficultyButtonImage.sprite = easyButton;
            PlayerPrefs.SetString("Difficulty", "Easy");
        }
        else
        {
            difficultyButtonImage.sprite = hardButton;
            PlayerPrefs.SetString("Difficulty", "Hard");
        }
    }

    public void QuitGame()
    {
        Application.Quit();
    }
}

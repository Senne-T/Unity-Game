using TMPro;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    [Header("Ball")]
    public GameObject ball;

    [Header("Player 1")]
    public GameObject playerOnePaddle;
    public GameObject playerOneGoal;


    [Header("Player 2")]
    public GameObject playerTwoPaddle;
    public GameObject playerTwoGoal;


    [Header("Scoreboard")]
    public GameObject playerOneText;
    public GameObject playerTwoText;

    private int playerOneScore;
    private int playerTwoScore;

    private Vector3 playerOneStartPos;
    private Vector3 playerTwoStartPos;

    private BallMovement ballMovement;

    void Start()
    {
        ballMovement = ball.GetComponent<BallMovement>();

        playerOneStartPos = playerOnePaddle.transform.position;
        playerTwoStartPos = playerTwoPaddle.transform.position;
    }

    public void PlayerOneScored()
    {
        playerOneScore++;
        playerOneText.GetComponent<TextMeshProUGUI>().text = playerOneScore.ToString();
        ResetPosition();
    }

    public void PlayerTwoScored()
    {
        playerTwoScore++;
        playerTwoText.GetComponent<TextMeshProUGUI>().text = playerTwoScore.ToString();
        ResetPosition();
    }

    public void ResetPosition()
    {
        ballMovement.Reset();

        playerOnePaddle.transform.position = playerOneStartPos;   
        playerTwoPaddle.transform.position = playerTwoStartPos;   
    }
}

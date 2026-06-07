using UnityEngine;

public class Goal : MonoBehaviour
{
    public bool isPlayerOneGoal;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if(isPlayerOneGoal)
        {
            GameObject.Find("GameManager").GetComponent<GameManager>().PlayerTwoScored();
        }
        else
        {
            GameObject.Find("GameManager").GetComponent<GameManager>().PlayerOneScored();
        }
    }
}

using TMPro;
using UnityEngine;

public class GameOver : MonoBehaviour
{
    public TextMeshProUGUI scoreText;

    void Start()
    {
        int finalScore = PlayerPrefs.GetInt("FinalScore");
        scoreText.text = "Final Score: " + finalScore;
    }

    private void Update()
    {
       
    }
}

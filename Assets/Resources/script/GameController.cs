using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class RPSGame_ImageVersion : MonoBehaviour
{
    public gameOverScene gameOverScene;

    public Image imgYou;
    public Image imgCom;

    public Sprite[] handSprites; // 0 = Scissors, 1 = Rock, 2 = Paper

    public TextMeshProUGUI txtYou;
    public TextMeshProUGUI txtCom;
    public TextMeshProUGUI resultText;

    private int scoreYou = 0;
    private int scoreCom = 0;

    public void PlayerChoose(int playerChoice)
    {
        int comChoice = Random.Range(0, 3);

        imgYou.sprite = handSprites[playerChoice];
        imgCom.sprite = handSprites[comChoice];

        int result = CheckWinner(playerChoice, comChoice);

        if (result == 0)
        {
            resultText.text = "Draw!";
        }
        else if (result == 1)
        {
            resultText.text = "You Win!";
            scoreYou++;
        }
        else
        {
            resultText.text = "Computer Wins!";
            scoreCom++;
        }

        UpdateScoreUI();

        // Example: End game when someone reaches 5 points
        if (scoreYou >= 2 || scoreCom >= 2)
        {
            gameOver();
        }
    }

    int CheckWinner(int p, int c)
    {
        if (p == c) return 0;

        if ((p == 0 && c == 2) ||
            (p == 1 && c == 0) ||
            (p == 2 && c == 1))
        {
            return 1;
        }

        return -1;
    }

    void UpdateScoreUI()
    {
        txtYou.text = scoreYou.ToString();
        txtCom.text = scoreCom.ToString();
    }

    public void gameOver()
    {
        string winner = scoreYou > scoreCom ? "YOU WIN!" : "COMPUTER WINS!";
        gameOverScene.Setup(scoreYou, winner);
    }

}

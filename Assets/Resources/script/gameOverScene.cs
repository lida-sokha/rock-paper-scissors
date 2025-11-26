using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class gameOverScene : MonoBehaviour
{
    public TextMeshProUGUI pointText;
    public TextMeshProUGUI resultText; // this will show WINNER

    public void Setup(int score, string winnerText)
    {
        gameObject.SetActive(true);

        pointText.text = score.ToString() + " Points";
        resultText.text = winnerText;   // Show "You Win!" or "Computer Wins!"
    }

    void Start()
    {
        gameObject.SetActive(false);
    }
    public void RestartButton()
    {
        SceneManager.LoadScene("SampleScene");
    }
    public void ExitButton()
    {
        SceneManager.LoadScene("StartScenes");
    }
}

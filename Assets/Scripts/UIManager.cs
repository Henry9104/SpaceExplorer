using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class UIManager : MonoBehaviour
{
    public TextMeshProUGUI loseScoreText;
    private void Start()
    {
        if (loseScoreText != null)
        {
            loseScoreText.text = "SCORE: " + PlayerPrefs.GetInt("Score", 0);
        }
    }

    public void LoadSceneByName(string sceneName)
    {
        if (!string.IsNullOrEmpty(sceneName))
        {

            SceneManager.LoadScene(sceneName);
        }
    }

    // Hàm thoát game, nếu cần
    public void QuitGame()
    {
        Application.Quit();
    }
}

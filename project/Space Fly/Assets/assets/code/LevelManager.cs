using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class LevelManager : MonoBehaviour
{
    private int score;
    public LevelState state;
    public TextMeshProUGUI text;
    public TextMeshProUGUI scoreText;

    public GameObject activeUI;
    public GameObject pausedUI;
    public GameObject losedUI;
    public void Update()
    {
        text.text = "Score: " + score;
        scoreText.text = "Score: " + score;
        if (state == LevelState.ACTIVE)
        {
            activeUI.SetActive(true);
            pausedUI.SetActive(false);
            losedUI.SetActive(false);
            Time.timeScale = 1;
        }
        if (state == LevelState.PAUSED)
        {
            activeUI.SetActive(false);
            pausedUI.SetActive(true);
            losedUI.SetActive(false);
            Time.timeScale = 0;
        }
        if (state == LevelState.LOSED)
        {
            activeUI.SetActive(false);
            pausedUI.SetActive(false);
            losedUI.SetActive(true);
            Time.timeScale = 0;
        }

    }

    public int getScore()
    {
        return score;
    }
    private void Start()
    {
        state = LevelState.ACTIVE;
        score = 0;
    }
    
    public void addScore()
    {
        score++;
        Debug.Log(score);
    }

    public void setPause()
    {
        state = LevelState.PAUSED;
    }

    public void setActive()
    {
        state = LevelState.ACTIVE;
    }
    
    public void QuitTheGame()
    {
        Application.Quit();
    }

    public void PlayAgain()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}

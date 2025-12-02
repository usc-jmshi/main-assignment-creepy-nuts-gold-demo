using TMPro;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class DeathScreenUI : MonoBehaviour
{
    public static DeathScreenUI Instance { get; private set; }
    public TextMeshProUGUI distanceText;
    public TextMeshProUGUI timeText;
    public TextMeshProUGUI scoreText;
    public Button mainMenuButton;
    public Button retryButton;

    private void Start()
    {
        gameObject.SetActive(false);
    }
    
    public void ShowDeathScreen()
    {
        if (gameObject.activeSelf == true)
        {
            gameObject.SetActive(false);
        }
        else
        {
            gameObject.SetActive(true);
        } 
    }

    private void OnEnable()
    {

    }

    //Need to get distnace and time from player. Maybe time in UI but distance tied to player x position
    public void GameOver(float distance, float time)
    {
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
        ShowDeathScreen();
        Time.timeScale = 0f;
        distanceText.text = distance.ToString("0");
        timeText.text = time.ToString("0.00");
        
        float score = distance / time * 100f + (distance - time);
        scoreText.text = score.ToString("0");
    }

    public void ReturntoMainMenu()
    {
        Time.timeScale = 1f;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
        SceneManager.LoadScene("MainMenu");
    }

    public void RestartGame()
    {
        ShowDeathScreen();
        Time.timeScale = 1f;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = false;
        GameManager.Instance.Restart();
    }
    
    
    private void Awake()
    {
        Instance = this;
    }

}

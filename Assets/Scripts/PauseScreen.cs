using UnityEngine.SceneManagement;
using UnityEngine;
using UnityEngine.UIElements;

public class PauseScreen : MonoBehaviour
{
    private VisualElement pauseContainer;
    private Label pauseTitle;
    private Button resumeButton;
    private Button mainMenuButton;
    private Slider mouseSensitivitySlider;
    private bool isPaused = false;

    private void OnEnable()
    {
        var root = GetComponent<UIDocument>().rootVisualElement;
        pauseContainer = root.Q<VisualElement>("pause-container");
        pauseTitle = root.Q<Label>("pause-title");
        resumeButton = root.Q<Button>("resume-button");

        mainMenuButton = root.Q<Button>("main-menu");
        mouseSensitivitySlider = root.Q<Slider>("mouse-sensitivity-slider");

        if (pauseTitle != null)
            pauseTitle.text = "Paused";
        if (resumeButton != null)
            resumeButton.text = "Resume";

        if (resumeButton != null)
            resumeButton.clicked += Resume;

        if (mainMenuButton != null)
        {
            mainMenuButton.text = "Main Menu";
            mainMenuButton.clicked += ReturnToMainMenu;
        }

        if (pauseContainer != null)
            pauseContainer.style.display = DisplayStyle.None;

        if (mouseSensitivitySlider != null)
    {
      mouseSensitivitySlider.RegisterCallback<ChangeEvent<float>>((evt) =>
      {
        PlayerController.Instance.SetSensitivity(evt.newValue);
      });
    }
    }

    private void Update()
    {
        // Only trigger pause with ESC
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            if (isPaused)
                Resume();
            else
                Pause();
        }
    }

    private void Pause()
    {
        if (pauseContainer == null) return;
        PlayerController.Instance.canMove = false;
        isPaused = true;
        pauseContainer.style.display = DisplayStyle.Flex;
        Time.timeScale = 0f;
        UnityEngine.Cursor.lockState = CursorLockMode.None;  // unlock mouse
        UnityEngine.Cursor.visible = true;

    }

    private void Resume()
    {
        if (pauseContainer == null) return;
        PlayerController.Instance.canMove = true;
        isPaused = false;
        pauseContainer.style.display = DisplayStyle.None;
        Time.timeScale = 1f;
        UnityEngine.Cursor.lockState = CursorLockMode.Locked;  // re-lock mouse
        UnityEngine.Cursor.visible = false;
    }

    private void ReturnToMainMenu()
    {
        Time.timeScale = 1f;
        UnityEngine.Cursor.lockState = CursorLockMode.None;
        UnityEngine.Cursor.visible = true;
        SceneManager.LoadScene("MainMenu");
    }
}
using UnityEngine;
using UnityEngine.UIElements;
using UnityEngine.SceneManagement;

public class MainMenuUI : MonoBehaviour
{
    private VisualElement tutorialPanel;
    private VisualElement menuPanel;

    private void OnEnable()
    {
        var root = GetComponent<UIDocument>().rootVisualElement;

        // Panels
        menuPanel = root.Q<VisualElement>("menu-panel");
        tutorialPanel = root.Q<VisualElement>("tutorial-panel");

        // Main menu buttons
        root.Q<Button>("play-button")?.RegisterCallback<ClickEvent>(ev => PlayGame());
        root.Q<Button>("tutorial-button")?.RegisterCallback<ClickEvent>(ev => OpenTutorialMenu());
        root.Q<Button>("quit-button")?.RegisterCallback<ClickEvent>(ev => QuitGame());

        // Tutorial submenu buttons
        root.Q<Button>("tutorial1-button")?.RegisterCallback<ClickEvent>(ev => LoadTutorial(1));
        root.Q<Button>("tutorial2-button")?.RegisterCallback<ClickEvent>(ev => LoadTutorial(2));
        root.Q<Button>("tutorial3-button")?.RegisterCallback<ClickEvent>(ev => LoadTutorial(3));
        root.Q<Button>("back-button")?.RegisterCallback<ClickEvent>(ev => BackToMain());
    }

    private void PlayGame()
    {
        SceneManager.LoadScene("Game");
    }

    private void OpenTutorialMenu()
    {
        menuPanel.style.display = DisplayStyle.None;
        tutorialPanel.style.display = DisplayStyle.Flex;
    }

    private void BackToMain()
    {
        tutorialPanel.style.display = DisplayStyle.None;
        menuPanel.style.display = DisplayStyle.Flex;
    }

    private void LoadTutorial(int id)
    {
        SceneManager.LoadScene($"Tutorial {id}");
    }

    private void QuitGame()
    {
        Application.Quit();
    }
}
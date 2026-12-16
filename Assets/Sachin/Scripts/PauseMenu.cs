using UnityEngine;
using UnityEngine.UI;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

public class PauseMenu : MonoBehaviour
{
    public GameObject menuPanel;     // MenuPanel (Pause + Exit buttons)
    public GameObject pausedPanel;   // PausedPanel (the "PAUSED" screen)
    public Button pauseButton;
    public Button exitButton;

    bool menuOpen;
    bool paused;
    CursorLockMode savedLock;
    bool savedVisible;

    void Start()
    {
        menuPanel.SetActive(false);
        pausedPanel.SetActive(false);
        pauseButton.onClick.AddListener(Pause);
        exitButton.onClick.AddListener(ExitGame);
    }

    void Update()
    {
        bool esc = false;
#if ENABLE_INPUT_SYSTEM
        if (Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame) esc = true;
#else
        if (Input.GetKeyDown(KeyCode.Escape)) esc = true;
#endif
        if (!esc) return;

        if (paused) Resume();
        else if (menuOpen) CloseMenu();
        else OpenMenu();
    }

    void OpenMenu()
    {
        menuOpen = true;
        savedLock = Cursor.lockState;
        savedVisible = Cursor.visible;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
        menuPanel.SetActive(true);
    }

    void CloseMenu()
    {
        menuOpen = false;
        menuPanel.SetActive(false);
        Cursor.lockState = savedLock;
        Cursor.visible = savedVisible;
    }

    void Pause()
    {
        paused = true;
        menuPanel.SetActive(false);
        pausedPanel.SetActive(true);
        Time.timeScale = 0f;
        AudioListener.pause = true;   // stops all music and sound effects
    }

    void Resume()
    {
        paused = false;
        pausedPanel.SetActive(false);
        Time.timeScale = 1f;
        AudioListener.pause = false;
        CloseMenu();
    }

    void ExitGame()
    {
        Time.timeScale = 1f;
        AudioListener.pause = false;
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }
}
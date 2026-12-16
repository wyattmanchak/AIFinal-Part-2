using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.EventSystems;

public class PauseManager : MonoBehaviour
{
    [SerializeField] GameObject _pauseMenu;
    private int _pauseInputValue;
    private int _lastPauseInputValue;
    public static bool _isPaused;

    [Header("First Selected Options")]
    [SerializeField] private GameObject _mainMenuFirst;

    [Header("All UI Windows")]
    [SerializeField] private GameObject[] _allUIWindows;

    public int PauseInputValue { get => _pauseInputValue; set => _pauseInputValue = value; }

    void Start()
    {
        _pauseMenu.SetActive(false);
        _isPaused = false;

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    void Update()
    {
        if (_lastPauseInputValue == 0 && _pauseInputValue == 1)
        {
            if (!_isPaused)
                PauseGame();
            else
                ResumeGame();
        }

        _lastPauseInputValue = _pauseInputValue;
    }

    private void PauseGame()
    {
        _pauseMenu.SetActive(true);
        _isPaused = true;

        Time.timeScale = 0;

        EventSystem.current.SetSelectedGameObject(_mainMenuFirst);

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    public void ResumeGame()
    {
        _pauseMenu.SetActive(false);
        _isPaused = false;

        Time.timeScale = 1;

        EventSystem.current.SetSelectedGameObject(null);

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;

        CloseAllUI();
    }

    private void CloseAllUI()
    {
        foreach (GameObject window in _allUIWindows)
        {
            window.SetActive(false);
        }
    }

    public void MainMenu()
    {
        Time.timeScale = 1;
        SceneManager.LoadScene(0);
    }

    public void QuitGame() { Application.Quit(); }
}

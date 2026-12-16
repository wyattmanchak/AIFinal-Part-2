using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.EventSystems;
using System.Collections;

public class MainMenu : MonoBehaviour
{
    [SerializeField] private float _transitionDuration;
    [SerializeField] private GameObject _mainMenuFirst;
    [SerializeField] private Animator _animator;
    [SerializeField] private GameData _gameData;

    void Start()
    {
        EventSystem.current.SetSelectedGameObject(_mainMenuFirst);
    }

    public void StartGame()
    {
        _gameData.Seed = Random.Range(10000, 99999);
        _gameData.NewSeed();
        StartCoroutine(LevelTransition());
    }

    private IEnumerator LevelTransition()
    {
        _animator.SetTrigger("Transition");

        Time.timeScale = 1;
        yield return new WaitForSeconds(_transitionDuration);

        SceneManager.LoadScene(1);
    }


    public void QuitGame() { Application.Quit(); }
}

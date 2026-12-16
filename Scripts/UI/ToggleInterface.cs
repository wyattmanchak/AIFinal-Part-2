using UnityEngine;
using UnityEngine.EventSystems;

public class ToggleInterface : MonoBehaviour
{
    [SerializeField] private GameObject _defaultActive;
    [SerializeField] private GameObject _defaultInactive;
    [Header("First Selected Options")]
    [SerializeField] private GameObject _mainFirst;

    public void ToggleActive()
    {
        if (_defaultActive.activeSelf)
        {
            _defaultActive.SetActive(false);
            _defaultInactive.SetActive(true);
            EventSystem.current.SetSelectedGameObject(_mainFirst);
        }
        else
        {
            _defaultActive.SetActive(true);
            _defaultInactive.SetActive(false);
        }
    }
}

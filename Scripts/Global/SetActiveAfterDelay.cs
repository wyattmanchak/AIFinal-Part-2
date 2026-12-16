using UnityEngine;

public class SetActiveAfterDelay : MonoBehaviour
{
    [SerializeField] private GameObject _object;
    [SerializeField] private float _delay;
    void Start()
    {
        Invoke(nameof(SetActive), _delay);
    }

    void SetActive()
    {
        _object.SetActive(true);
    }
}

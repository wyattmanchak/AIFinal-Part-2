using UnityEngine;

public class CameraBoxConfiner : MonoBehaviour
{
    [SerializeField] GameData _gameData;
    private Collider2D _collider;

    void OnEnable()
    {
        _collider = GetComponent<BoxCollider2D>();
    }

    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
            _gameData._cameraConfiner.BoundingShape2D = _collider;
    }
}

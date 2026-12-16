using Unity.Cinemachine;
using UnityEngine;

public class SetCamera : MonoBehaviour
{
    [SerializeField] GameData _gameData;
    void Awake()
    {
        _gameData._cameraConfiner = GetComponent<CinemachineConfiner2D>();
    }
}

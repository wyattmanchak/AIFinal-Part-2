using UnityEngine;

public class GenerateNextRoom : MonoBehaviour
{
    [SerializeField] GameData _gameData;
    private bool _hasGenerated;

    [SerializeField] Transform _endPosition;

    void GenerateNewRoom()
    {
        int room;
        while (true)
        {
            room = _gameData.RandomNumberGenerator.Next(0, _gameData.Rooms.Count - 1);
            if (room != _gameData.LastRoom)
                break;
        }

        Instantiate(_gameData.Rooms[room], _endPosition.position, _endPosition.rotation);
        _gameData.LastRoom = room;
        _hasGenerated = true;
    }

    void OnTriggerEnter2D(Collider2D collision)
    {
        if (_hasGenerated)
            return;

        if (collision.CompareTag("Player"))
            GenerateNewRoom();
    }
}

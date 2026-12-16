using Unity.Cinemachine;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "GameData", menuName = "Scriptable Objects/GameData")]
public class GameData : ScriptableObject
{
    public CinemachineConfiner2D _cameraConfiner;
    public int Seed;
    public System.Random RandomNumberGenerator;
    public List<GameObject> Rooms;
    public int LastRoom;
    public Transform Player;

    public void NewSeed()
    {
        RandomNumberGenerator = new System.Random(Seed);
    }
}

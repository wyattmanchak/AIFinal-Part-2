using UnityEngine;
using UnityEngine.Events;

[CreateAssetMenu(fileName = "SOEvent", menuName = "Scriptable Objects/SOEvent")]
public class SOEvent : ScriptableObject
{
    public UnityAction<Vector2, float, float> _SOEvent;

    public void CallEvent(Vector2 location, float rotation, float xLocalScale)
    {
        _SOEvent.Invoke(location, rotation, xLocalScale);
    }
}

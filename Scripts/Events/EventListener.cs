using UnityEngine;

public class EventListener : MonoBehaviour
{
    [SerializeField] SOEvent _SO;
    [SerializeField] ObjectPool _objectPool;

    void OnEnable()
    {
        _SO._SOEvent += TriggerPool;
    }

    void OnDisable()
    {
        _SO._SOEvent -= TriggerPool;
    }

    void TriggerPool(Vector2 location, float rotation, float xLocalScale)
    {
        _objectPool.GetObject(location, rotation, xLocalScale);
    }
}

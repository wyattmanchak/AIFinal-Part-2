using System.Collections.Generic;
using UnityEngine;

public class ObjectPool : MonoBehaviour
{
    [SerializeField] private GameObject _prefab;
    private Queue<GameObject> _pool = new Queue<GameObject>();
    private IPoolable _poolable;

    public GameObject GetObject(Vector3 position, float rotation, float xLocalScale)
    {
        if (_pool.Count > 0)
        {
            GameObject obj = _pool.Dequeue();
            obj.SetActive(true);
            obj.transform.position = position;
            obj.transform.rotation = Quaternion.Euler(0f, 0f, rotation);
            obj.transform.localScale = new Vector3(xLocalScale, 1, 1);

            if (obj.TryGetComponent(out this._poolable))
                this._poolable.OnSpawn();

            return obj;
        }

        GameObject child = Instantiate(_prefab);
        child.transform.SetParent(transform, true);
        child.transform.position = position;
        child.transform.rotation = Quaternion.Euler(0f, 0f, rotation);
        child.transform.localScale = new Vector3(xLocalScale, 1, 1);
            
        if (child.TryGetComponent(out IPoolable _poolable))
            _poolable.OnSpawn();

        return child;
    }

    public void ReturnObject(GameObject obj)
    {
        obj.SetActive(false);
        _pool.Enqueue(obj);
    }
}
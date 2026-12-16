using UnityEngine;

public class Bullet : MonoBehaviour, IPoolable
{
    [SerializeField] private float _speed;
    [SerializeField] private int _damage;
    [SerializeField] private bool _affectPlayer;
    private Rigidbody2D _rb;
    private ObjectPool _objectPool;
    private IDamagable _damageableObject;
    [SerializeField] SOEvent _spawnSO;
    [SerializeField] SOEvent _explodeSO;

    void Awake()
    {
        _rb = GetComponent<Rigidbody2D>();
    }

    public void OnSpawn()
    {
        _rb.linearVelocity = transform.right * _speed;
        _spawnSO.CallEvent(transform.position, transform.rotation.z, 1);
    }

    void OnTriggerEnter2D(Collider2D collision)
    {
        if (!_affectPlayer && collision.gameObject.CompareTag("Player"))
            return;

        if (_affectPlayer && collision.gameObject.CompareTag("Enemy"))
            return;

        _objectPool = transform.parent.GetComponent<ObjectPool>();

        if (collision.gameObject.TryGetComponent(out _damageableObject))
        {
            _damageableObject.Damage(_damage);
            _explodeSO.CallEvent(transform.position, transform.rotation.z, 1);
            _objectPool.ReturnObject(gameObject);
        }
        else if (collision.gameObject.CompareTag("Ground"))
        {
            _explodeSO.CallEvent(transform.position, transform.rotation.z, 1);
            _objectPool.ReturnObject(gameObject);
        }
    }
}

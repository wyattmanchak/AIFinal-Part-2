using UnityEngine;

public class DamageHitbox : MonoBehaviour
{
    [SerializeField] private int _damage;
    [SerializeField] private bool _affectPlayer;

    void OnTriggerEnter2D(Collider2D collision)
    {
        if (!_affectPlayer && collision.gameObject.CompareTag("Player"))
            return;
        else
        {
            if (collision.gameObject.TryGetComponent<IDamagable>(out IDamagable hitObject))
                hitObject.Damage(_damage);
        }
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        if (!_affectPlayer && collision.gameObject.CompareTag("Player"))
            return;
        else
        {
            if (collision.gameObject.TryGetComponent<IDamagable>(out IDamagable hitObject))
                hitObject.Damage(_damage);
        }
    }
}

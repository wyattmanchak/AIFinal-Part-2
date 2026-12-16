using System.Collections;
using UnityEngine;

public class EnemyHealth : MonoBehaviour, IDamagable
{
    [SerializeField] private int _maxHealth;
    [SerializeField] private DamageHitbox _hitBox;

    [SerializeField] private FlyingFSM _flyingFSM;
    [SerializeField] private GroundFSM _groundFSM;
    [SerializeField] private ShootState _shootState;

    private bool _isDead;
    
    int _health;
    public int Health { get => _health; set => _health = value; }

    [SerializeField] private Animator _animator;

    [SerializeField] private SOEvent _hurtEvent;

    private FlashSprite _flash;

    void Awake()
    {
        _health = _maxHealth;
        _flash = GetComponent<FlashSprite>();
    }

    public void Damage(int damage)
    {
        if (_isDead)
            return;
        _hurtEvent.CallEvent(transform.position, 0, 1);
        _health -= damage;

        _flash.Flash();

        if (_health <= 0)
            StartCoroutine(Die());
    }

    public void Heal(int bonus)
    {
        
    }

    IEnumerator Die()
    {
        if (_shootState != null)
            _shootState._canShoot = false;
            
        _isDead = true;

        if (_flyingFSM != null)
        {
            _flyingFSM.SwitchState(_flyingFSM._idleState);
            _flyingFSM.CanMove = false;
        }
        else if (_groundFSM != null)
        {
            _groundFSM.SwitchState(_groundFSM._idleState);
            _groundFSM.CanMove = false;
            GetComponent<Rigidbody2D>().gravityScale = 0;
        }

        _hitBox.GetComponent<Collider2D>().enabled = false;
        Destroy(_hitBox);
        _animator.SetTrigger("Die");
        yield return new WaitForSeconds(.5f);
        
        if (_shootState != null)
            _shootState._canShoot = false;

        yield return new WaitForSeconds(.5f);
        Destroy(gameObject);
    }
}

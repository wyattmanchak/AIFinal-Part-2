using UnityEngine;

public class DoorHealth : MonoBehaviour, IDamagable
{
    int _health;
    public int Health { get => _health; set => _health = value; }
    [SerializeField] private Animator _animator;
    [SerializeField] private SOEvent _doorEvent;

    void OnEnable()
    {
        _animator.ResetTrigger("Open");
        _animator.SetTrigger("Reset");
    }

    public void Damage(int damage)
    {
        _doorEvent.CallEvent(transform.position, 0, 1);
        _animator.ResetTrigger("Reset");
        _animator.SetTrigger("Open");
    }

    public void Heal(int bonus)
    {
        
    }
}

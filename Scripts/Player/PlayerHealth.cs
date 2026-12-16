using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class PlayerHealth : MonoBehaviour, IDamagable
{
    [SerializeField] private int _maxHealth;
    [SerializeField] private Slider _slider;
    [SerializeField] private SOEvent _hurtEvent;
    [SerializeField] private float _knockbackForce;

    private PlayerController _controller;

    [SerializeField] private FlashSprite _hurtFlash;
    [SerializeField] private FlashSprite _healFlash;

    int _health;
    public int Health { get => _health; set => _health = value; }

    void Awake()
    {
        _health = _maxHealth;

        _controller = GetComponent<PlayerController>();
    }

    void Start()
    {
        _slider.value = _health;
    }

    public void Damage(int damage)
    {
        _health -= damage;
        _slider.value = _health;

        _controller.KnockBack(_knockbackForce);

        _hurtEvent.CallEvent(transform.position, 0, 1);

        _hurtFlash.Flash();

        if (_health <= 0)
        {
            SceneManager.LoadScene(0);
        }
    }

    public void Heal(int bonus)
    {
        _health += bonus;
        if (_health > _maxHealth)
            _health = _maxHealth;
        _slider.value = _health;
        _healFlash.Flash();
    }
}

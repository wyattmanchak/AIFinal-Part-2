public interface IDamagable
{
    int Health { get; set; }
    void Damage(int damage);
    void Heal(int bonus);
}

public interface IPoolable
{
    void OnSpawn();
}

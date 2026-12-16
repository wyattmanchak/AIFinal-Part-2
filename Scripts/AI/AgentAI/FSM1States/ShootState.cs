using System.Collections;
using UnityEngine;

public class ShootState : AgentBaseState
{
    [SerializeField] private float _attackForce;
    [SerializeField] private float _telegraphTime;
    [SerializeField] private float _attackDuration;
    [SerializeField] private float _cooldownDuration;

    [SerializeField] private SOEvent _bulletSO;

    public bool _canShoot = true;

    private FlyingFSM _FSM;
    internal override void Initilize(Transform player, float movementSpeed, Animator animator, Rigidbody2D rb, CreateGrid grid)
    {
        _canShoot = true;
        _FSM = GetComponent<FlyingFSM>();
        base.Initilize(player, movementSpeed, animator, rb, grid);
    }

    internal override void EnterState()
    {
        _rb.linearVelocity = Vector2.zero;
        FacePlayer();
        StartCoroutine(Shoot());
    }

    internal override void SpecificUpdate()
    {
        
    }

    internal override void AgentFixedUpdate()
    {

    }

    internal override void ExitState()
    {
        _rb.linearVelocity = Vector2.zero;
    }

    IEnumerator Shoot()
    {
        if (!_canShoot)
            yield break;

        yield return new WaitForSeconds(_telegraphTime);

        if (!_canShoot)
            yield break;

        FacePlayer();

        Vector2 direction = ((Vector2)_player.position - (Vector2)transform.position).normalized;
        _rb.linearVelocity = direction * -_attackForce;

        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
        _bulletSO.CallEvent(transform.position, angle, 1);

        yield return new WaitForSeconds(_attackDuration);

        _rb.linearVelocity = Vector2.zero;
        FacePlayer();

        yield return new WaitForSeconds(_cooldownDuration);

        FacePlayer();

        _FSM.SwitchState(_FSM._idleState);
    }
}

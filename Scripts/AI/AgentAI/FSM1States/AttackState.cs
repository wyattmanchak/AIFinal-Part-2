using System.Collections;
using UnityEngine;

public class AttackState : AgentBaseState
{
    [SerializeField] private float _attackForce;
    [SerializeField] private float _telegraphTime;
    [SerializeField] private float _attackDuration;
    [SerializeField] private float _cooldownDuration;
    private FlyingFSM _FSM;
    internal override void Initilize(Transform player, float movementSpeed, Animator animator, Rigidbody2D rb, CreateGrid grid)
    {
        _FSM = GetComponent<FlyingFSM>();
        base.Initilize(player, movementSpeed, animator, rb, grid);
    }

    internal override void EnterState()
    {
        _rb.linearVelocity = Vector2.zero;
        StartCoroutine(Attack());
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

    IEnumerator Attack()
    {
        yield return new WaitForSeconds(_telegraphTime);
        FacePlayer();

        Vector2 direction = ((Vector2)_player.position - (Vector2)transform.position).normalized;
        _rb.linearVelocity = direction * _attackForce;

        yield return new WaitForSeconds(_attackDuration);

        _rb.linearVelocity = Vector2.zero;
        FacePlayer();

        yield return new WaitForSeconds(_cooldownDuration);

        _FSM.SwitchState(_FSM._idleState);
    }
}

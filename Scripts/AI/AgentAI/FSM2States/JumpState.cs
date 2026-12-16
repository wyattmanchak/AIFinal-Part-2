using System.Collections;
using UnityEngine;

public class JumpState : AgentBaseState
{
    [SerializeField] private float _jumpForce;
    [SerializeField] private float _telegraphTime;
    [SerializeField] private float _jumpDuration;
    [SerializeField] private float _cooldownDuration;
    private GroundFSM _FSM;
    internal override void Initilize(Transform player, float movementSpeed, Animator animator, Rigidbody2D rb, CreateGrid grid)
    {
        _FSM = GetComponent<GroundFSM>();
        base.Initilize(player, movementSpeed, animator, rb, grid);
    }

    internal override void EnterState()
    {
        _animator.SetTrigger("Jump");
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
        FacePlayer();
        yield return new WaitForSeconds(_telegraphTime);
        FacePlayer();

        _rb.linearVelocity = transform.up * _jumpForce;
        
        yield return new WaitForSeconds(_jumpDuration);

        _rb.linearVelocity = Vector2.zero;
        FacePlayer();

        yield return new WaitForSeconds(_cooldownDuration);

        _FSM.SwitchState(_FSM._idleState);
    }
}

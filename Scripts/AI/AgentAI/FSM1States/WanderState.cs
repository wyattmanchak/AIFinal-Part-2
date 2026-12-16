using UnityEngine;

public class WanderState : AgentBaseState
{
    [SerializeField] private float _wanderRange;
    private Vector2 _target;

    internal override void Initilize(Transform player, float movementSpeed, Animator animator, Rigidbody2D rb, CreateGrid grid)
    {
        base.Initilize(player, movementSpeed, animator, rb, grid);
    }

    internal override void EnterState()
    {
        NewTarget();
    }

    internal override void SpecificUpdate()
    {
        float distance = Vector2.Distance(transform.position, _target);
        if (distance <= .5f)
            NewTarget();

        RequestPath(_target);
    }

    internal override void AgentFixedUpdate()
    {
        base.AgentFixedUpdate();
    }

    internal override void ExitState()
    {
        // _animator.SetBool("WalkForwards", false);
    }

    private void NewTarget()
    {
        float randX = _origin.x + Random.Range(-_wanderRange, _wanderRange);
        float randY = _origin.y + Random.Range(-_wanderRange, _wanderRange);
        _target = new Vector2 (randX, randY);
    }
}

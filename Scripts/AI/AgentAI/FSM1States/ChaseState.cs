using UnityEngine;

public class ChaseState : AgentBaseState
{
    internal override void Initilize(Transform player, float movementSpeed, Animator animator, Rigidbody2D rb, CreateGrid grid)
    {
        base.Initilize(player, movementSpeed, animator, rb, grid);
    }

    internal override void EnterState()
    {
        // _animator.SetBool("WalkForwards", true);
    }

    internal override void SpecificUpdate()
    {
        RequestPath(_player.position);
        FacePlayer();
    }

    internal override void AgentFixedUpdate()
    {
        base.AgentFixedUpdate();
    }

    internal override void ExitState()
    {
        // _animator.SetBool("WalkForwards", false);
    }
}

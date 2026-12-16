using UnityEngine;

public class RoamState : AgentBaseState
{
    private bool _isGoingRight;

    [Header("Wall Check Settings")]
    [SerializeField] private float _checkHeight;
    [SerializeField] private float _checkWidth = 0.45f;
    public LayerMask _groundLayer;

    private bool _canSwitchDirections;

    internal override void Initilize(Transform player, float movementSpeed, Animator animator, Rigidbody2D rb, CreateGrid grid)
    {
        base.Initilize(player, movementSpeed, animator, rb, grid);
    }

    internal override void EnterState()
    {
        if (_isGoingRight)
            transform.localScale = new Vector3(-1, 1, 1);
        else
            transform.localScale = new Vector3(1, 1, 1);
    }

    internal override void SpecificUpdate()
    {
        if (_isGoingRight && Physics2D.OverlapBox(transform.position, new Vector2(_checkWidth, _checkHeight), 0, _groundLayer))
        {
            transform.localScale = new Vector3(1, 1, 1);
            _isGoingRight = false;
            _canSwitchDirections = false;
            Invoke(nameof(ReleaseSwitchLock), 1);
        }
        else if (!_isGoingRight && Physics2D.OverlapBox(transform.position, new Vector2(_checkWidth, _checkHeight), 0, _groundLayer))
        {
            transform.localScale = new Vector3(-1, 1, 1);
            _isGoingRight = true;
            _canSwitchDirections = false;
            Invoke(nameof(ReleaseSwitchLock), 1);
        }
    }

    internal override void AgentFixedUpdate()
    {
        if (_isGoingRight)
            _rb.linearVelocity = transform.right * _movementSpeed;
        else
            _rb.linearVelocity = -transform.right * _movementSpeed;
    }

    internal override void ExitState()
    {

    }

    void ReleaseSwitchLock()
    {
        
    }
}

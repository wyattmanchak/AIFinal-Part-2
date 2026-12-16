using UnityEngine;

public class FlyingFSM : MonoBehaviour
{
    [Header("Stats")]
    [SerializeField] private float _speed;

    [SerializeField] private float _attackDistance;
    [SerializeField] private float _chaseDistance;
    [SerializeField] private float _wanderDistance;
    [SerializeField] private float _idleDistance;

    [SerializeField] private float _retreatDistance;

    [SerializeField] private bool _isShootingAgent;

    [SerializeField] private LayerMask _obstacleMask;

    private bool _canMove = true;

    private Vector3 _origin;
    private bool _isOutOfRoom;

    [Header("States")]
    private AgentBaseState _currentState;

    public AgentBaseState _idleState;
    private AttackState _attackState;
    private ShootState _shootState;
    private ChaseState _chaseState;
    private WanderState _wanderState;

    [Header("Refrences")]
    [SerializeField] private Animator _animator;
    [SerializeField] private CreateGrid grid;
    [SerializeField] private GameData _gameData;
    private Transform _player;
    private Rigidbody2D _rb;

    public bool CanMove { get => _canMove; set => _canMove = value; }

    void Start()
    {
        _origin = transform.position;
        _rb = GetComponent<Rigidbody2D>();
        _player = _gameData.Player;

        InitilizeStates();
        _currentState = _idleState;
    }

    void Update()
    {
        if (!_canMove)
            return;
        
        if (_currentState != _idleState)
            _currentState.SpecificUpdate();
    }

    void FixedUpdate()
    {
        if (!_canMove)
            return;

        if ((_currentState == _attackState || _currentState == _shootState) && _currentState != _idleState)
            return;

        SelectState();

        if (_currentState != _idleState)
            _currentState.AgentFixedUpdate();
    }

    void SelectState() // Exits old state then enters new state if valid
    {
        if (_isOutOfRoom)
        {
            SwitchState(_wanderState);
            return;
        }

        float distanceToPlayer = Vector2.Distance(transform.position, _player.transform.position);
        float distanceToOrigin = Vector2.Distance(transform.position, _origin);

        if (distanceToPlayer > _idleDistance && distanceToOrigin > _retreatDistance)
        {
            SwitchState(_wanderState);
            return;
        }

        if (distanceToPlayer > _idleDistance)
        {
            SwitchState(_idleState);
            return;
        }

        if (distanceToPlayer < _attackDistance && HasLineOfSight(_player))
        {
            if (_isShootingAgent)
                SwitchState(_shootState);
            else
                SwitchState(_attackState);
            
            return;
        }

        if (distanceToPlayer < _chaseDistance)
        {
            SwitchState(_chaseState);
            return;
        }

        if (!_isShootingAgent && distanceToPlayer < _wanderDistance)
        {
            SwitchState(_wanderState);
            return;
        }
    }

    public void SwitchState(AgentBaseState state) // Exits old state then enters new state if valid
    {
        if (state == _currentState)
            return;

        if (_currentState != _idleState)
            _currentState.ExitState();

        _currentState = state;

        if (_currentState != _idleState)
            _currentState.EnterState();
    }

    void InitilizeStates()
    {
        if (_isShootingAgent)
        {
            _shootState = GetComponent<ShootState>();
            _shootState.Initilize(_player, _speed, _animator, _rb, grid);
        }
        else
        {
            _attackState = GetComponent<AttackState>();
            _attackState.Initilize(_player, _speed, _animator, _rb, grid);
        }

        _chaseState = GetComponent<ChaseState>();
        _wanderState = GetComponent<WanderState>();

        _chaseState.Initilize(_player, _speed, _animator, _rb, grid);
        _wanderState.Initilize(_player, _speed, _animator, _rb, grid);
    }


    public bool HasLineOfSight(Transform target) // Used for trigger attacks on player in most cases
    {
        Vector2 origin = transform.position;
        Vector2 targetPos = target.position;
        Vector2 direction = targetPos - origin;
        float distance = direction.magnitude;

        if (distance > _attackDistance)
            return false;

        RaycastHit2D hit = Physics2D.Raycast(transform.position, direction.normalized, distance, _obstacleMask);

        return hit.collider == null;
    }

    // Tracks if the agent has left their assigned room
    // if so then they will wander back to their origin
    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Room"))
            _isOutOfRoom = false;
    }

    void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Room"))
            _isOutOfRoom = true;
    }
}

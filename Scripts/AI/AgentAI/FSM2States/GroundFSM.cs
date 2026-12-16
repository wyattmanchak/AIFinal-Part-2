using UnityEngine;

public class GroundFSM : MonoBehaviour
{
    [Header("Stats")]
    [SerializeField] private float _speed;

    [SerializeField] private float _idleDistance;
    [SerializeField] private float _attackDistance;
    [SerializeField] private float _hopInPlaceTimer;
    private float _currentHopInPlaceTime = 0;

    [SerializeField] private LayerMask _obstacleMask;

    private bool _canMove = true;

    [Header("States")]
    private AgentBaseState _currentState;

    public AgentBaseState _idleState;
    private RoamState _roamState;
    private SlashAttackState _attackState;
    private JumpState _jumpState;

    [Header("Refrences")]
    [SerializeField] private Animator _animator;
    [SerializeField] private GameData _gameData;
    private Transform _player;
    private Rigidbody2D _rb;

    public bool CanMove { get => _canMove; set => _canMove = value; }

    void Start()
    {
        _rb = GetComponent<Rigidbody2D>();
        _player = _gameData.Player;

        InitilizeStates();
        _currentState = _idleState;
    }

    void Update()
    {
        if (!_canMove)
            return;

        _currentHopInPlaceTime += Time.deltaTime;
        
        if (_currentState != _idleState)
            _currentState.SpecificUpdate();
    }

    void FixedUpdate()
    {
        if (!_canMove)
            return;

        if ((_currentState == _attackState || _currentState == _jumpState) && _currentState != _idleState)
            return;

        SelectState();

        if (_currentState != _idleState)
            _currentState.AgentFixedUpdate();
    }

    void SelectState() // Switches states based on conditions
    {
        float distanceToPlayer = Vector2.Distance(transform.position, _player.transform.position);

        if (distanceToPlayer > _idleDistance)
        {
            SwitchState(_idleState);
            _currentHopInPlaceTime = 0;
            return;
        }

        if (distanceToPlayer < _attackDistance)
        {
            SwitchState(_attackState);
            _currentHopInPlaceTime = 0;
            return;
        }

        if (_currentHopInPlaceTime > _hopInPlaceTimer)
        {
            SwitchState(_jumpState);
            _currentHopInPlaceTime = 0;
            return;
        }

        SwitchState(_roamState);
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
        _attackState = GetComponent<SlashAttackState>();
        _roamState = GetComponent<RoamState>();
        _jumpState = GetComponent<JumpState>();

        CreateGrid grid = new CreateGrid();

        _attackState.Initilize(_player, _speed, _animator, _rb, grid);
        _roamState.Initilize(_player, _speed, _animator, _rb, grid);
        _jumpState.Initilize(_player, _speed, _animator, _rb, grid);
    }
}

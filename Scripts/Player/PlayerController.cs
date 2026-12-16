using UnityEngine;
using System.Collections;

public class PlayerController : MonoBehaviour
{
    [Header("Values")]
    [SerializeField] private float _moveSpeed;
    [SerializeField] private float _fireCooldown;
    private bool _canFire = true;
    [SerializeField] private float _normalColliderHeight;
    [SerializeField] private float _morphColliderHeight;

    [SerializeField] private float _knockBackDuration;

    [Header("Conditions")]
    int _directionFacing = 1;
    private bool _knockedBack;

    #region States
    public enum MovementState {Idle, Walking, Jumping, Crouching};
    public MovementState _currentMovementState = MovementState.Idle;
    public enum AimState {Forwards, Up, Down};
    public AimState _currentAimState = AimState.Forwards;
    #endregion

    [Header("Jump Values")]
    [SerializeField] private float _jumpStrength;
    [SerializeField] private float _fallStrength;
    [SerializeField] private float _jumpCooldown;
    [SerializeField] private float _fallInitiationSpeed;
    [SerializeField] private float _maxFallSpeed;
    [SerializeField] private float _gravity;
    private float _yVelocity;
    private bool _canJump = true;

    [Header("Jump Buffer & Cyote Time")]
    [SerializeField] private float _coyoteTime;
    private float _coyoteTimer;

    [SerializeField] private float _jumpBuffer;
    private float _jumpBufferTimer;
    private bool _jumpButtonHeld;

    [Header("Refrences")]
    [SerializeField] private InputReader _inputReader;
    [SerializeField] private GroundCheck _groundCheck;
    [SerializeField] private GroundCheck _headCheck;
    [SerializeField] private Animator _animator;
    [SerializeField] private SOEvent _bulletSO;
    [SerializeField] private SOEvent _rocketBulletSO;
    [SerializeField] private SOEvent _jumpSO;
    [SerializeField] private Transform _bulletSpawn;
    [SerializeField] private GameData _gameData;
    private BoxCollider2D _collider;
    private Rigidbody2D _rb;

    [Header("Inputs")]
    private Vector2 _moveValue;
    private Vector2 _lookValue;
    private int _jumpValue;

    void Awake()
    {
        _gameData.Player = transform;
    }

    void Start()
    {
        _rb = GetComponent<Rigidbody2D>();
        _collider = GetComponent<BoxCollider2D>();
    }

    #region Inputs

    void OnEnable()
    {
        _inputReader.Initilize();
        _inputReader.MoveEvent += SetMove;
        _inputReader.LookEvent += SetLook;
        _inputReader.JumpEvent += Jump;
        _inputReader.FireEvent += Fire;
        _inputReader.RocketFireEvent += RocketFireEvent;
    }

    void OnDisable()
    {
        _inputReader.MoveEvent -= SetMove;
        _inputReader.LookEvent -= SetLook;
        _inputReader.JumpEvent -= Jump;
        _inputReader.FireEvent -= Fire;
        _inputReader.RocketFireEvent -= RocketFireEvent;
    }

    void SetMove(Vector2 moveValue)
    {
        _moveValue = moveValue;
    }

    void SetLook(Vector2 lookValue)
    {
        _lookValue = lookValue;
    }

    void Jump(float jumpValue)
    {
        _jumpValue = (int)jumpValue;
    }

    void Fire()
    {
        if ((_currentMovementState == MovementState.Idle || _currentMovementState == MovementState.Walking) && _canFire)
        {
            Vector2 dir = _bulletSpawn.TransformVector(Vector3.right);
            float angle = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg;

            _bulletSO.CallEvent(_bulletSpawn.position, angle, 1);
            _canFire = false;
            Invoke(nameof(CanFireAgain), _fireCooldown);
        }
    }

    void RocketFireEvent()
    {
        return; // Ran out of time to setup rocket looting and ammo UI

        if ((_currentMovementState == MovementState.Idle || _currentMovementState == MovementState.Walking) && _canFire)
        {
            Vector2 dir = _bulletSpawn.TransformVector(Vector3.right);
            float angle = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg;

            _rocketBulletSO.CallEvent(_bulletSpawn.position, angle, 1);
            _canFire = false;
            Invoke(nameof(CanFireAgain), _fireCooldown);
        }
    }

    void CanFireAgain()
    {
        _canFire = true;
    }

    #endregion

    void Update()
    {
        if (_moveValue.x > 0 && _directionFacing < 0)
            FlipCharacter();
        else if (_moveValue.x < 0 && _directionFacing > 0)
            FlipCharacter();
            
        if (_jumpValue == 1)
            _jumpButtonHeld = true;

        SetStates();
    }

    void SetStates()
    {
        if (!_groundCheck.isGrounded())
        {
            _currentMovementState = MovementState.Jumping;
        }
        else if (_moveValue.y < -.4f || _headCheck.isGrounded())
        {
            _currentMovementState = MovementState.Crouching;
        }
        else if (_moveValue.x > 0 || _moveValue.x < 0)
        {
            _currentMovementState = MovementState.Walking;
        }
        else
        {
            _currentMovementState = MovementState.Idle;
        }

        if (_lookValue.y > 0)
        {
            _currentAimState = AimState.Up;
        }
        else if (_lookValue.y < 0)
        {
            _currentAimState = AimState.Down;
        }
        else
        {
            _currentAimState = AimState.Forwards;
        }
    }


    void FixedUpdate()
    {
        if (!_knockedBack)
        {
            JumpBufferAndCyoteTimeCounters();
            JumpCheck();

            _yVelocity += _gravity * Time.fixedDeltaTime;
            
            if (_yVelocity < _maxFallSpeed)
                _yVelocity = _maxFallSpeed;
        }

        _rb.linearVelocity = new Vector2(_moveValue.x * _moveSpeed, _yVelocity);

        Animate();
    }
    void Animate()
    {
        _animator.SetBool("Ball", false);
        _animator.SetBool("Walking", false);
        _animator.SetBool("Up", false);
        _animator.SetBool("Down", false);


        if (_currentMovementState == MovementState.Jumping || _currentMovementState == MovementState.Crouching)
            _animator.SetBool("Ball", true);
        else if (_moveValue.x > 0 || _moveValue.x < 0)
        {
            if (_yVelocity < 0)
                _yVelocity = 0;
            _animator.SetBool("Walking", true);
        }
        else if (_yVelocity < 0)
            _yVelocity = 0;

        if (_currentAimState == AimState.Up)
            _animator.SetBool("Up", true);
        else if (_currentAimState == AimState.Down)
            _animator.SetBool("Down", true);


        if (_currentMovementState == MovementState.Crouching || _currentMovementState == MovementState.Jumping)
            _collider.size = new Vector2(_collider.size.x, _morphColliderHeight); 
        else
            _collider.size = new Vector2(_collider.size.x, _normalColliderHeight);
    }

    #region Jump

    private void JumpBufferAndCyoteTimeCounters()
    {
        bool grounded = _groundCheck.isGrounded();
        
        if (_jumpButtonHeld)
            _jumpBufferTimer += 1 * Time.deltaTime;
        else
            _jumpBufferTimer = 0;

        if (!grounded)
            _coyoteTimer += 1 * Time.deltaTime;
        else
            _coyoteTimer = 0;
    }

    private void JumpCheck()
    {
        //Checks if the player should jump at this current frame
        if (_jumpBufferTimer <= _jumpBuffer && _jumpBufferTimer != 0 && _coyoteTimer <= _coyoteTime && _canJump && !_headCheck.isGrounded())
        {
            StartCoroutine(JumpCooldown());
            JumpAction(_jumpStrength);
        }

        //Checks if the player should start falling at this current frame
        if (_jumpValue == 0 && !_groundCheck.isGrounded() && _yVelocity > 0)
        {
            _jumpButtonHeld = false;
            _yVelocity = 0;
        }
        else if (_jumpValue == 0)
        {
            _jumpButtonHeld = false;
        }
    }

    private void JumpAction(float jumpStrength)
    {
        _jumpSO.CallEvent(transform.position, 0, 1);

        if (_yVelocity < 0)
            _yVelocity = 0;
        
        _yVelocity += jumpStrength;

        _coyoteTimer = 0;
        _jumpBufferTimer = 0;
    }

    private IEnumerator JumpCooldown()
    {
        _canJump = false;
        yield return new WaitForSeconds(_jumpCooldown);
        _canJump = true;
    }

    #endregion

    void FlipCharacter()
    {
        _directionFacing *= -1;
        transform.localScale = new Vector3(_directionFacing, 1, 1);
    }

    public void KnockBack(float force)
    {
        _yVelocity = force;
        _knockedBack = true;
        Invoke(nameof(ReleaseKnockback), _knockBackDuration);
    }

    private void ReleaseKnockback()
    {
        _knockedBack = false;
    }
}

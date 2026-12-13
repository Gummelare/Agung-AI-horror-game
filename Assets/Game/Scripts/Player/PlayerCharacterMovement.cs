using UnityEngine;

public class CharacterMovement : MonoBehaviour
{
    [SerializeField]
    private float _walkSpeed = 1;
    [SerializeField]
    private float _sprintSpeed = 2;
    [SerializeField]
    private float _acceleration = 0.5f;
    [SerializeField]
    private float _gravityScale = 1;
    [SerializeField]
    private CharacterController _characterController;
    private Vector3 _movementDirection;
    private Vector3 _velocityXZ;
    private float _velocityY;
    private bool _isGrounded;
    private bool _isSprint;
    private float _currentSpeed = 1;


    public bool IsSprint => _isSprint; 

    public bool Enabled {get; private set;} = true;
    public void SetEnabled(bool isEnabled)     
    {
        Enabled = isEnabled;
    }
    public void SetMoveDirection(Vector2 inputDirection)
    {
        _movementDirection = new Vector3(inputDirection.x, 0, inputDirection.y);
    }

    public void SetSprint(bool isSprint)
    {
        _isSprint = isSprint;
        if(isSprint == true)
        {
            HUDManager.Instance.staminaUI.SetVisible(true);
        }
    }

    public void Move()
    {
        if (Enabled == true)
        {
            CalculatedVelocityXZ();
            CalculatedVelocityY();
            Vector3 velocity = new Vector3(_velocityXZ.x, _velocityY, _velocityXZ.z);
            _characterController.Move(velocity * Time.deltaTime);
        }

    }

    private void Awake()
    {
        _currentSpeed = _walkSpeed;
    }

    public void Update()
    {
        CheckIsGround();
        CalculatedAcceleration();
        ResetVelocityY();
        Move();
    }

    private void CheckIsGround()
    {
        LayerMask groundLayer = LayerMask.GetMask("Ground");
        _isGrounded = Physics.CheckSphere(transform.position, 0.5f, groundLayer);
    }

    private void CalculatedAcceleration()
    {
        if (_movementDirection.magnitude > 0.01f)
        {
            if (_isSprint)
            {
                _currentSpeed = _currentSpeed + _acceleration * Time.deltaTime;
            }
            else
            {
                _currentSpeed = _currentSpeed - _acceleration * Time.deltaTime;
            }
            _currentSpeed = Mathf.Clamp(_currentSpeed, _walkSpeed, _sprintSpeed);
        }
        else
        {
            _currentSpeed = 0;
        }
    }

    private void CalculatedVelocityXZ()
    {
        Transform cameraTransform = Camera.main.transform;
        Vector3 xDirection = _movementDirection.x * cameraTransform.right;
        Vector3 zDirection = _movementDirection.z * cameraTransform.forward;
        Vector3 direction = xDirection + zDirection;
        direction.y = 0;

        if (_movementDirection.magnitude > 0.01f)
        {
            _velocityXZ = direction.normalized * _currentSpeed;
        }
        else
        {
            _velocityXZ = Vector3.zero;
        }
    }

    private void CalculatedVelocityY()
    {
        _velocityY = _velocityY + Physics.gravity.y * _gravityScale * Time.deltaTime;
    }

    private void ResetVelocityY()
    {
        if (_isGrounded == true && _velocityY < 0)
        {
            _velocityY = -2;
        }
    }
}

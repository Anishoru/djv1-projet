using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections;

[RequireComponent(typeof(CharacterController))]
public class PlayerMovement : MonoBehaviour
{
    [SerializeField] private float moveSpeed = 5f;

    private CharacterController _characterController;
    private Animator _characterAnimator;
    private InputAction _moveAction;
    private InputAction _jumpAction;
    private float _verticalVelocity;
    private float _gravity = -9.81f;
    private int _forwardID;
    private int _backwardID;
    private int _leftID;
    private int _rightID;
    private int _groundedID;
    private int _canmoveID;
    private int _landID;
    private bool _wasGrounded;
    
    
    void Start()
    {
        _moveAction = InputSystem.actions.FindAction("Move");
        _jumpAction = InputSystem.actions.FindAction("Jump");
        _characterController = GetComponent<CharacterController>();
        _characterAnimator = GetComponent<Animator>();
        _forwardID = Animator.StringToHash("Forward");
        _backwardID = Animator.StringToHash("Backward");
        _leftID = Animator.StringToHash("Left");
        _rightID = Animator.StringToHash("Right");
        _groundedID = Animator.StringToHash("Grounded");
        _canmoveID = Animator.StringToHash("CanMove");
        _landID = Animator.StringToHash("Land");
    }

    void Update()
    {
        Vector2 moveInput = _moveAction.ReadValue<Vector2>();
        if (_characterController.isGrounded)
        {
            if (!_wasGrounded)
            {
                _characterAnimator.Play(_landID);
            }
            _verticalVelocity = _jumpAction.IsPressed() ? 3f : -0.05f;
            _characterAnimator.SetBool(_groundedID, true);
            _wasGrounded = true;
        }
        else
        {
            _verticalVelocity = Mathf.Clamp(_verticalVelocity + _gravity * Time.deltaTime, -10f, 10f);
            _characterAnimator.SetBool(_groundedID, false);
            _wasGrounded = false;
        }
        
        _characterAnimator.SetBool(_forwardID, moveInput.y > 0);
        _characterAnimator.SetBool(_backwardID, moveInput.y < 0);
        _characterAnimator.SetBool(_leftID, moveInput.x < 0);
        _characterAnimator.SetBool(_rightID, moveInput.x > 0);
        Vector3 moveDirection = transform.forward * moveInput.y + transform.right * moveInput.x;
        moveDirection.y = _verticalVelocity;

        _characterController.Move(moveSpeed * Time.deltaTime * moveDirection);
    }

    IEnumerator CanMove()
    {
        yield return new WaitForSeconds(0.5f);
        _characterAnimator.SetBool(_canmoveID, true);
    }
}

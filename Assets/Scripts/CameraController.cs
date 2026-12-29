using UnityEngine;
using UnityEngine.InputSystem;

public class CameraController : MonoBehaviour
{
    [SerializeField] private Transform playerBody;
    [SerializeField] private Transform cameraPivot;
    [SerializeField] private float sensitivity = 50f;

    private InputAction _lookAction;
    private float _yaw;
    private float _pitch;

    void Start()
    {
        _lookAction = InputSystem.actions.FindAction("Look");

        if (playerBody == null)
        {
            playerBody = transform;
        }

        //Cursor.lockState = CursorLockMode.Locked;
        //Cursor.visible = false;
    }

    void Update()
    {
        Vector2 lookInput = _lookAction.ReadValue<Vector2>();

        _yaw += lookInput.x * sensitivity * Time.deltaTime;
        _pitch = Mathf.Clamp(_pitch - lookInput.y * sensitivity * Time.deltaTime, -90f, 90f);

        playerBody.rotation = Quaternion.Euler(0f, _yaw, 0f);
        cameraPivot.localRotation = Quaternion.Euler(_pitch, 0f, 0f);
        
    }
}

using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class PlayerCharacter : Character
{
    [SerializeField] private float speed = 4f;
    [SerializeField] private float angularSpeed = 360f;
    
    private int _moveID;
    private int _shootID;
    
    private Camera _mainCamera;
    private CharacterController _characterController;

    protected void Awake()
    {
        _mainCamera = Camera.main;
        _characterController = GetComponent<CharacterController>();
        _animator = GetComponentInChildren<Animator>();
        _moveID = Animator.StringToHash("IsMoving");
        _shootID = Animator.StringToHash("Shoot");
        
        
    }

    protected void Update()
    {
        if (Input.GetMouseButton(0))
        {
            var ray = _mainCamera.ScreenPointToRay(Input.mousePosition);

            var plane = new Plane(Vector3.up, Vector3.zero);
            if (plane.Raycast(ray, out var x))
            {
                var targetPosition = ray.GetPoint(x);
                var position = transform.position;

                var directionToTarget = targetPosition - position;
                directionToTarget.y = 0;

                var dot = Vector3.Dot(transform.forward, directionToTarget.normalized);
                var speedPenalty = (dot + 1f) / 2f;

                var newPosition = Vector3.MoveTowards(position, targetPosition, speedPenalty * speed * Time.deltaTime);
                _characterController.Move(newPosition - position);

                transform.rotation = Quaternion.RotateTowards(
                    transform.rotation,
                    Quaternion.LookRotation(directionToTarget),
                    angularSpeed * Time.deltaTime);
                _animator.SetBool(_moveID, true);
            }
        }
        else
        {
            _animator.SetBool(_moveID, false);
        }
        if (Input.GetMouseButtonDown(1))
        {
            GameObject obj = Instantiate(bullet, transform.position, transform.rotation);
            obj.transform.Translate(Vector3.forward * 1f);
            obj.SetActive(true);
            _animator.SetTrigger(_shootID);
            
        }
    }
}

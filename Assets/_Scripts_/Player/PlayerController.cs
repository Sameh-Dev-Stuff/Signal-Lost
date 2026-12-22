using UnityEngine;
using NaughtyAttributes;

public class PlayerController : MonoBehaviour
{
    [SerializeField, BoxGroup("Elements"), Required] private Rigidbody rb;
    private InputManager _inputs;
    private Camera _camera;
   
    
    [SerializeField, BoxGroup("Settings"), Range(0,10)] private float walkSpeed = 5f;
    [SerializeField, BoxGroup("Settings"), Range(0,10)] private float runSpeed = 5f;
    [SerializeField, BoxGroup("Settings"), Range(0,10)] private float rotationSpeed = 10f;
    [SerializeField, BoxGroup("Settings")] private LayerMask groundMask;
    
    private bool _isGamepadAiming;
    private Vector2 _lastMousePosition;
    private float _speed;

    private void Start()
    {
        if (!rb) rb = GetComponent<Rigidbody>();
        if (!_inputs) _inputs = InputManager.Instance;
        _lastMousePosition = _inputs.AimPointInput();
        _camera = Camera.main;
    }

    private void FixedUpdate()
    {
        Rotation();
        
        if (_inputs.SprintInput())
        {
            SprintMovement();
        }
        else
        {
            Movement();
        }
    }

    private void Movement()
    {
        Vector3 diraction = new Vector3(_inputs.MoveInput().x , 0 , _inputs.MoveInput().y);
        
        diraction = diraction.normalized;
        
        rb.MovePosition(transform.position + diraction * (walkSpeed * Time.fixedDeltaTime));
    }
    
    private void SprintMovement()
    {
        rb.MovePosition(transform.position + transform.forward * ( runSpeed * Time.fixedDeltaTime));
    }
    
    private void Rotation()
    {
        Ray ray = _camera.ScreenPointToRay(UiManager.Instance.CrosshairPosition());
        
        if (Physics.Raycast(ray, out RaycastHit hitInfo,Mathf.Infinity ,groundMask))
        {
            Vector3 dir = hitInfo.point - transform.position;
                
            dir.y = 0;

            if (dir.sqrMagnitude > 0.1)
            {
                Quaternion targetRotation = Quaternion.LookRotation(dir);

                Quaternion newRotation = Quaternion.Slerp(rb.rotation, targetRotation, rotationSpeed * Time.fixedDeltaTime);
                    
                rb.MoveRotation(newRotation);
            }
        }
        
    }
}
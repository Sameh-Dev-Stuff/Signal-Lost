using System;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class UiManager : MonoBehaviour
{
    public static UiManager Instance { get; private set; }

    [Header("Scenes")]
    [SerializeField] private SceneReference mineManuScene;
    [SerializeField] private SceneReference gamePlayScene;

    [Header("Crosshair")]
    [SerializeField] private RectTransform crosshair;
    [Tooltip("Crosshair movement speed when aiming with the gamepad (pixels per second).")]
    [SerializeField,Range(10f,30f)] private float gamepadCrosshairSpeed = 10f;

    [Header("Aiming")]
    [SerializeField] private Camera playerCamera;
    [SerializeField] private LayerMask groundMask;

    private InputManager _inputs;
    private bool _isGamepadAiming;
    private Vector2 _lastMousePosition;
    private Vector2 _lastCrosshairPosition;

    private void Awake()
    {
        if (Instance != null)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(this);
    }
    
    private void Start()
    {
        _inputs = InputManager.Instance;
        
        _inputs.PauseInput().performed += ActiveUiMap;
        _inputs.UnPauseInput().performed += ActivePlayerMap;
    }

    private void Update()
    {
        if (_inputs && crosshair)
        {
            crosshair.position = CrosshairPosition();
        }
    }

    public void LoadMineManuScene()
    {
        // mineManuScene.LoadScene();
        SceneManager.LoadScene(1);
    }

    public void LoadGamePlayScene()
    {
        gamePlayScene.LoadScene();
    }

    public void QuitGame()
    {
        Application.Quit();

        #if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
        #endif
    }

    private void ActivePlayerMap(InputAction.CallbackContext context)
    {
        if (SceneManager.GetActiveScene().buildIndex == gamePlayScene.BuildIndex)
        {
            _inputs.SwitchToPlayerActionMap();
        }
    }
    
    private void ActiveUiMap(InputAction.CallbackContext context)
    {
        _inputs.SwitchToUiActionMap();
    }
    
    
    public Vector2 CrosshairPosition()
    {
        Vector2 mousePos = _inputs.AimPointInput();
        Vector2 gamepadDir = _inputs.AimDirectionInput();

        if (gamepadDir.sqrMagnitude > 0.01f)
        {
            _isGamepadAiming = true;
            // Scaled by 100 to keep the Inspector value small.
            Vector3 gamepadCrosshairPosition = gamepadDir * ((gamepadCrosshairSpeed * 100) * Time.deltaTime);

            gamepadCrosshairPosition += crosshair.position;

            _lastCrosshairPosition = gamepadCrosshairPosition;
            
            return gamepadCrosshairPosition;
        }

        if (mousePos != _lastMousePosition)
        {
            _isGamepadAiming = false;
            _lastMousePosition = mousePos;
            _lastCrosshairPosition = mousePos;
        }

        if (_isGamepadAiming == false)
        {
            return mousePos;
        }

        return _lastCrosshairPosition;
    }

    private void OnDrawGizmos()
    {
        if (Application.isPlaying == false)
        {
            return;
        }
        Gizmos.color = Color.red;
        Ray ray = playerCamera.ScreenPointToRay(_inputs.AimPointInput());
        if (Physics.Raycast(ray, out RaycastHit hitInfo,Mathf.Infinity ,groundMask))
        {
            
            Gizmos.DrawSphere(hitInfo.point,0.2f);
        }
    }
}

using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;


// Singleton — persists across scenes.
// Single source of truth for Action Map switching and all input reads.
// Cursor management lives here only; UiManager must NOT touch the cursor.

public class InputManager : MonoBehaviour
{
    //  Singleton
    public static InputManager Instance { get; private set; }

    
    //  Private — Input System
    private InputActionsData _actionsData;

    private InputActionMap _playerMap;
    private InputActionMap _uiMap;
    
    [Header("Player Actions")]
    private InputAction _moveAction;
    private InputAction _attackAction;
    private InputAction _sprintAction;
    private InputAction _reloadAction;
    private InputAction _aimDirectionAction;
    private InputAction _aimPointAction;
    private InputAction _pauseAction;
    private InputAction _interactAction;

    [Header("UI Actions")] 
    private InputAction _unPauseAction;
    
    private void Awake()
    {
        if (Instance != null)
        {
            Destroy(gameObject);
            return;
        }
        else
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        
        
        _actionsData = new InputActionsData();

        _playerMap = _actionsData.PlayerMap;
        _uiMap = _actionsData.UiMap;
        
        // Player Actions
        _moveAction = _actionsData.PlayerMap.Move;
        _attackAction = _actionsData.PlayerMap.Attack;
        _aimPointAction = _actionsData.PlayerMap.AimPoint;
        _aimDirectionAction = _actionsData.PlayerMap.AimDirection;
        _sprintAction = _actionsData.PlayerMap.Sprint;
        _reloadAction = _actionsData.PlayerMap.Reload;
        _pauseAction = _actionsData.PlayerMap.Pause;
        _interactAction = _actionsData.PlayerMap.Interact;
        
        
        // UI Actions
        _unPauseAction = _actionsData.UiMap.UnPause;
        
        
        ApplyMapForScene(SceneManager.GetActiveScene());
    }

    private void Start()
    {
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true; 
    }

    private void OnEnable()
    {
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    private void OnDisable()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    //  Scene handling
    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        ApplyMapForScene(scene);
    }

    /// <summary>
    /// Decides which Action Map should be active for a given scene.
    /// Main Menu (index 0) → UI map.  Everything else → Player map.
    /// </summary>
    private void ApplyMapForScene(Scene scene)
    {
        if (scene.buildIndex == 0)
        {
            SwitchToUiActionMap();
        }
        else
        {
            SwitchToPlayerActionMap();
        }
    }

    //  Action Map switching  (single source of truth)
    
    // Enables UI map, disables Player map, unlocks cursor
    public void SwitchToUiActionMap()
    {
        _playerMap.Disable();
        _uiMap.Enable();
        print("UI");

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible   = true;
    }

    //Enables Player map, disables UI map, locks cursor
    public void SwitchToPlayerActionMap()
    {
        _uiMap.Disable();
        _playerMap.Enable();
        print("Player");

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible   = false;
    }

    //  Input reads

    #region Plsyer Map Actions

    public Vector2 MoveInput()            => _moveAction.ReadValue<Vector2>();
    public Vector2 AimDirectionInput()    => _aimDirectionAction.ReadValue<Vector2>();
    public Vector2 AimPointInput()        => _aimPointAction.ReadValue<Vector2>();

    public bool AttackInputIsPressed()    => _attackAction.IsPressed();
    public bool AttackInputClick()        => _attackAction.WasPressedThisFrame();
    public bool SprintInput()             => _sprintAction.IsPressed();
    public bool ReloadInput()             => _reloadAction.WasPressedThisFrame(); 
    public InputAction PauseInput()       => _pauseAction;
    public bool InteractInput()           => _interactAction.WasPressedThisFrame();

    #endregion


    #region UI Map Actions

    public InputAction UnPauseInput() => _unPauseAction;

    #endregion
}
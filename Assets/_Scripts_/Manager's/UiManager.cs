using System;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class UiManager : MonoBehaviour
{
    public static UiManager Instance { get; private set;}
    
    [SerializeField] private SceneReference mineManuScene;
    [SerializeField] private SceneReference gamePlayScene;

    private InputManager _inputs;
    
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
    
    private void OnEnable()
    {
        _inputs = InputManager.Instance;
        
        _inputs.PauseInput().performed += ActiveUiMap;
        _inputs.UnPauseInput().performed += ActivePlayerMap;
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
    
}

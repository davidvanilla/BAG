using UnityEngine;
using UnityEngine.InputSystem;

public class GameManager : MonoBehaviour
{
    private InputSystem_Actions _playerControlls;
    private void Awake()
    {
        _playerControlls = new InputSystem_Actions();
        _playerControlls.Enable();
    }

    private void OnEnable()
    {
        _playerControlls.UI.Escape.performed += OnEscape;
        _playerControlls.UI.LeftClick.performed += OnLeftClick;
    }

    private void OnDisable()
    {
        _playerControlls.UI.Escape.performed -= OnEscape;
        _playerControlls.UI.LeftClick.performed -= OnLeftClick;
        _playerControlls.Disable();
    }
    void Start()
    {
        
        
        Cursor.visible = false;
        Cursor.lockState = CursorLockMode.Locked;
        Screen.fullScreen = true;
        Application.targetFrameRate = 30;
        QualitySettings.vSyncCount = 0;
        //var allObjects = FindObjectsByType<GameObject>(FindObjectsSortMode.None);
        //Debug.Log($"Total GameObjects: {allObjects.Length}");


#if UNITY_ANDROID && !UNITY_EDITOR
        // Immediately enter immersive sticky mode (bars hidden, swipe to reveal temporarily)
        using (var unityPlayer = new AndroidJavaClass("com.unity3d.player.UnityPlayer"))
        {
            var activity = unityPlayer.GetStatic<AndroidJavaObject>("currentActivity");
            activity.Call("runOnUiThread", new AndroidJavaRunnable(() =>
            {
                var view = activity.Call<AndroidJavaObject>("getWindow").Call<AndroidJavaObject>("getDecorView");
                int flags = (int)view.Call<long>("getSystemUiVisibility");

                // Add immersive sticky flags
                flags |= 0x00000002;   // SYSTEM_UI_FLAG_HIDE_NAVIGATION
                flags |= 0x00000004;   // SYSTEM_UI_FLAG_FULLSCREEN
                flags |= 0x00001000;   // SYSTEM_UI_FLAG_IMMERSIVE_STICKY
                flags |= 0x00000100;   // SYSTEM_UI_FLAG_LAYOUT_STABLE
                flags |= 0x00000200;   // SYSTEM_UI_FLAG_LAYOUT_HIDE_NAVIGATION

                view.Call("setSystemUiVisibility", flags);
            }));
        }
#endif
        //Screen.SetResolution(1280, 720, true);


        // initinlize health
        //GameEvents.TriggerHealthChanged();
    }

    public void ShowCursor()
    {
        Cursor.visible = true;
        Cursor.lockState = CursorLockMode.None;
    }

    public void HideCursor()
    {
        Cursor.visible = false;
        Cursor.lockState = CursorLockMode.Locked;
    }
    private void OnEscape(InputAction.CallbackContext ctx)
    {
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }
    private void OnLeftClick(InputAction.CallbackContext ctx)
    {
        if (Cursor.lockState == CursorLockMode.None)
        {
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }
    }

    void Update()
    {
       
    }
}
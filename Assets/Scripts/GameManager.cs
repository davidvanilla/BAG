using System.Collections;
using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    private Button restartButton;

    private InputSystem_Actions _playerControlls;
    private Stack<string> History;
    [SerializeField] private string DefaultPage = "HomePage";
    private Dictionary<string, GameObject> pageMap = new();
    private Coroutine deathMenuCoroutine;
    private GameObject Pages;
    [SerializeField] private LoadingScreenController loadingController;

    private void Awake()
    {
        
        // 1. Kill duplicates immediately
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        // 2. Set up the true singleton
        Instance = this;
        DontDestroyOnLoad(gameObject);


        Time.timeScale = 0;
        // 3. Now initialize everything else
        History = new Stack<string>();
        History.Push(DefaultPage);
        Pages = GameObject.Find("Pages");

        foreach (Transform child in Pages.transform)
        {
            pageMap[child.name] = child.gameObject;
            child.gameObject.SetActive(false);
        }


        //Activate default page
        if (pageMap.ContainsKey(DefaultPage))
            pageMap[DefaultPage].SetActive(true);

        _playerControlls = new InputSystem_Actions();
        _playerControlls.Enable();

        
    }

    private void OnEnable()
    {
        _playerControlls.UI.Escape.performed += OnEscape;
        _playerControlls.UI.LeftClick.performed += OnLeftClick;
        SceneManager.sceneLoaded += OnSceneLoaded;
        GameEvents.DeathMenu += HandleDeathMenu;
    }
    private void OnDisable()
    {
        if (_playerControlls != null)
        {
            _playerControlls.UI.Escape.performed -= OnEscape;
            _playerControlls.UI.LeftClick.performed -= OnLeftClick;

            _playerControlls.Disable();
        }
        SceneManager.sceneLoaded -= OnSceneLoaded;
        GameEvents.DeathMenu -= HandleDeathMenu;
    }

    private void HandleDeathMenu()
    {
        if (deathMenuCoroutine != null)
            StopCoroutine(deathMenuCoroutine);

        deathMenuCoroutine = StartCoroutine(ShowDeathMenuAfterDelay(2f));

    }

    public void ClearDeathCoroutine()
    {
        if (deathMenuCoroutine != null)
        {
            StopCoroutine(deathMenuCoroutine);
            deathMenuCoroutine = null;
        }
        
    }
    private IEnumerator ShowDeathMenuAfterDelay(float delaySeconds)
    {
        // Wait for the specified time in real seconds, ignoring time scale.
        yield return new WaitForSecondsRealtime(delaySeconds);

        // Freeze gameplay
        Time.timeScale = 0f;

        // Now show the UI
        Pages.SetActive(true);
        OpenPage("DeathMenuPage");

        
    }
   

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        GameEvents.TriggerHealthChanged();
        GameEvents.TriggerAmoCountChanged();
    }


    public void LoadSceneWithLoading(string sceneName)
    {
        // Show the loading page (it should be in pageMap as "LoadingPage")
        OpenPage("LoadingPage");

        // Ensure time is running so the animation plays (unscaled time already handles it)
        Time.timeScale = 1f;

        // Subscribe to completion event to clean up
        loadingController.OnLoadingComplete += OnLoadingCompleteHandler;

        // Start the async load
        loadingController.StartLoading(sceneName);
    }

    private void OnLoadingCompleteHandler()
    {
        loadingController.OnLoadingComplete -= OnLoadingCompleteHandler;

        // Hide the loading page and any other menu
        CloseAllPages();

        // Optionally set timeScale to 1 (already is) or whatever your game needs
        Time.timeScale = 1f;

        // Trigger any initialisation that needs to happen after the scene is fully live
        GameEvents.TriggerHealthChanged();
        GameEvents.TriggerAmoCountChanged();
    }
    private void OpenDeathMenuPage()
    {
        OpenPage("DeathMenuPage");
    }

    private void Back()
    {
        // Can't go back beyond the default page (or if only one page left)
        if (History.Count <= 1)
        {
            // Optionally hide the whole UI or just ignore
            Pages.SetActive(false);
            return;
        }

        // Remove current (the one we're leaving)
        string currentPageName = History.Pop();
        pageMap[currentPageName].SetActive(false);

        // Activate previous without removing
        string previousPageName = History.Peek();
        pageMap[previousPageName].SetActive(true);
    }

    private void OpenPage(string pageName)
    {
        if (!pageMap.ContainsKey(pageName))
        {
            Debug.LogError($"Page '{pageName}' not found in pageMap!");
            return;
        }

        // Deactivate current page if any
        if (History.Count > 0)
        {
            string current = History.Peek();
            if (pageMap.ContainsKey(current))
                pageMap[current].SetActive(false);
        }

        History.Push(pageName);
        pageMap[pageName].SetActive(true);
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

    public void CloseAllPages()
    {
        // Hide the whole UI canvas
        if (Pages != null)
            Pages.SetActive(false);

        // Clear the navigation history
        History.Clear();
        History.Push(DefaultPage);

        // Deactivate all pages so nothing is left visually "on"
        foreach (var page in pageMap.Values)
            page.SetActive(false);
    }

    void Update()
    {
       
    }
}
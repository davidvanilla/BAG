using System;
using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class LoadingScreenController : MonoBehaviour
{
    [Header("Cover Art")]
    public Image coverImage;
    public Slider progressBar;
    public float minimumDisplayTime = 2.0f;
    public float sliderSmoothSpeed = 5.0f;

    // Callback when loading is finished and scene is activated
    public event Action OnLoadingComplete;

    private Coroutine loadCoroutine;

    public bool autoStart;
    public string defaultScene = "MainMenu";

    private void Start()
    {
        if (autoStart)
        {
            StartLoading(defaultScene);
        }
        
    }
    /// <summary>Call this to start the loading process.</summary>
    public void StartLoading(string sceneName)
    {
        if (loadCoroutine != null)
            StopCoroutine(loadCoroutine);

        loadCoroutine = StartCoroutine(LoadAsync(sceneName));
    }



    private IEnumerator LoadAsync(string sceneName)
    {
        float startTime = Time.unscaledTime;   // use unscaled so it works even if timeScale is 0
        float currentSliderValue = 0f;

        AsyncOperation operation = SceneManager.LoadSceneAsync(sceneName);
        operation.allowSceneActivation = false;

        // Safety: if the operation completes instantly (rare), still honour minimum time
        while (!operation.isDone)
        {
            float realProgress = Mathf.Clamp01(operation.progress / 0.9f);
            currentSliderValue = Mathf.Lerp(currentSliderValue, realProgress,
                Time.unscaledDeltaTime * sliderSmoothSpeed);

            if (progressBar != null)
                progressBar.value = currentSliderValue;

            // Scene is ready to activate?
            if (operation.progress >= 0.9f)
            {
                float elapsed = Time.unscaledTime - startTime;
                if (elapsed >= minimumDisplayTime && currentSliderValue >= 0.99f)
                {
                    if (progressBar != null) progressBar.value = 1f;
                    operation.allowSceneActivation = true;
                    break;
                }
                else
                {
                    // Force slider towards 1.0 while waiting for minimum time
                    currentSliderValue = Mathf.MoveTowards(currentSliderValue, 1f,
                        Time.unscaledDeltaTime / Mathf.Max(0.01f, minimumDisplayTime - elapsed));
                }
            }

            yield return null;
        }

        // The new scene is now active – fire callback
        OnLoadingComplete?.Invoke();
        loadCoroutine = null;
    }
}
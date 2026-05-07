using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class LoadingScreenController : MonoBehaviour
{
    [Header("Cover Art")]
    public Image coverImage;               // Drag your cover art Image here

    [Header("Loading Bar (Optional)")]
    public Slider progressBar;             // Leave unassigned if you don't want a bar

    [Header("Settings")]
    public string nextSceneName = "MainMenu";
    public float minimumDisplayTime = 2.0f;   // Show the cover art for at least this long
    public float sliderSmoothSpeed = 5.0f;    // How fast the slider catches up to real progress

    private void Start()
    {
        StartCoroutine(LoadNextSceneAsync());
    }

    private IEnumerator LoadNextSceneAsync()
    {
        float startTime = Time.time;
        float currentSliderValue = 0f;

        // Begin loading the next scene asynchronously, but don't activate yet
        AsyncOperation operation = SceneManager.LoadSceneAsync(nextSceneName);
        operation.allowSceneActivation = false;

        while (!operation.isDone)
        {
            // Real progress (0 to 0.9). After 0.9 it's ready to activate.
            float realProgress = Mathf.Clamp01(operation.progress / 0.9f);

            // Debug: print the raw progress so you can see what's happening in the Console
            Debug.Log($"Raw progress: {operation.progress:F2}");

            // Smoothly move the displayed slider value towards the real progress
            currentSliderValue = Mathf.Lerp(currentSliderValue, realProgress, Time.deltaTime * sliderSmoothSpeed);

            // Update the UI slider if it exists
            if (progressBar != null)
            {
                progressBar.value = currentSliderValue;
                Debug.Log($"Slider value: {currentSliderValue:F2}");   // Optional debug
            }

            // If the scene is fully loaded (progress ≥ 0.9)
            if (operation.progress >= 0.9f)
            {
                // Wait until both: minimum display time has passed AND the slider animation has visually reached 1.0
                float elapsed = Time.time - startTime;
                if (elapsed >= minimumDisplayTime && currentSliderValue >= 0.99f)
                {
                    // Finalise the slider at exactly 1.0
                    if (progressBar != null)
                        progressBar.value = 1f;

                    // Activate the loaded scene
                    operation.allowSceneActivation = true;
                    yield break;   // Exit the coroutine
                }
                else
                {
                    // Keep the slider moving towards 1.0 even if real progress is already 1.0
                    // (guarantees the bar fills smoothly during the remaining minimum time)
                    currentSliderValue = Mathf.MoveTowards(currentSliderValue, 1f, Time.deltaTime / Mathf.Max(0.01f, minimumDisplayTime - elapsed));
                }
            }

            yield return null;
        }
    }
}
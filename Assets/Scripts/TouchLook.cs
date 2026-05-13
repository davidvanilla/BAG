using Unity.Cinemachine; // Add this namespace
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class TouchLook : MonoBehaviour, IPointerDownHandler, IPointerUpHandler, IDragHandler
{
    [Header("Sensitivity")]
    public float sensitivity = 0.1f;

    [Header("Cinemachine")]
    public CinemachineCamera virtualCamera; // Drag your CinemachineCamera here

    private CinemachineOrbitalFollow orbitalFollow;
    private Vector2 lastTouchPosition;
    private bool isTouching = false;
    private Vector2 smoothedDelta;


    private void OnEnable() => SceneManager.sceneLoaded += OnSceneLoaded;
    private void OnDisable() => SceneManager.sceneLoaded -= OnSceneLoaded;

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        // Find the *current* Cinemachine camera in the newly loaded scene
        var cam = GameObject.FindAnyObjectByType<CinemachineCamera>();
        if (cam != null)
        {
            virtualCamera = cam;
            orbitalFollow = cam.GetComponent<CinemachineOrbitalFollow>();
        }
        else
        {
            Debug.LogWarning("TouchLook: No CinemachineCamera found after scene load.");
            orbitalFollow = null;
        }
    }
    private void Start()
    {
        if (virtualCamera != null)
            orbitalFollow = virtualCamera.GetComponent<CinemachineOrbitalFollow>();
        else
            Debug.LogError("TouchLook: No CinemachineCamera assigned!");
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        if (IsRightSide(eventData.position))
        {
            isTouching = true;
            lastTouchPosition = eventData.position;
        }
    }

    public void OnDrag(PointerEventData eventData)
    {
        if (!isTouching || orbitalFollow == null) return;

        Vector2 delta = eventData.position - lastTouchPosition;

        // IMPORTANT: no time scaling
        lastTouchPosition = eventData.position;

        float deadzonePixels = 2f; 
        if (delta.sqrMagnitude < deadzonePixels * deadzonePixels)
            return;

        float sensitivityFactor = sensitivity;
        smoothedDelta = Vector2.Lerp(smoothedDelta, delta, 1f - 0.3f);
        orbitalFollow.HorizontalAxis.Value += smoothedDelta.x * sensitivityFactor;
        orbitalFollow.VerticalAxis.Value -= smoothedDelta.y * sensitivityFactor;


        orbitalFollow.VerticalAxis.Value = Mathf.Clamp(
            orbitalFollow.VerticalAxis.Value,
            -80f,
            80f
        );
        // Optional but VERY important: keep values sane (prevents runaway drift)
        orbitalFollow.HorizontalAxis.Value = Mathf.Repeat(orbitalFollow.HorizontalAxis.Value, 360f);


       
    }

    public void OnPointerUp(PointerEventData eventData)
    {
       

        isTouching = false;
        lastTouchPosition = Vector2.zero;
    }

    private bool IsRightSide(Vector2 screenPos)
    {
        return screenPos.x > Screen.width * 0.5f;
    }
}
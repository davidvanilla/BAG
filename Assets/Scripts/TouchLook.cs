using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.EventSystems;
using Unity.Cinemachine; // Add this namespace

public class TouchLook : MonoBehaviour, IPointerDownHandler, IPointerUpHandler, IDragHandler
{
    [Header("Sensitivity")]
    public float sensitivity = 0.1f;

    [Header("Cinemachine")]
    public CinemachineCamera virtualCamera; // Drag your CinemachineCamera here

    private CinemachineOrbitalFollow orbitalFollow;
    private Vector2 lastTouchPosition;
    private bool isTouching = false;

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

        if (delta.sqrMagnitude < 0.001f) return;

        float sensitivityFactor = sensitivity;

        orbitalFollow.HorizontalAxis.Value += delta.x * sensitivityFactor;
        orbitalFollow.VerticalAxis.Value -= delta.y * sensitivityFactor;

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
using Assets.Scripts;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;


public enum ButtonType
{
    None,
    Sprint,
    Aim
}
[RequireComponent(typeof(Button))]
public class IconToggle : MonoBehaviour
{
    [Header("Sprites")]
    public Sprite offSprite;
    public Sprite onSprite;

    public ButtonType buttonType;

    [Header("UI References")]
    public Image iconImage;

    [Header("State")]
    [SerializeField] private bool _isOn = false;

    private Button button;

    public bool IsOn
    {
        get => _isOn;
        private set
        {
            if (_isOn != value)
            {
                _isOn = value;
                Debug.Log($"[IconToggle] State changed to: {_isOn}");
                switch (buttonType)
                {
                    case ButtonType.None:
                        break;
                    case ButtonType.Sprint:
                        GameEvents.TriggerSetSprint(_isOn);
                        GameState.isMobileSprintButtonOn = _isOn;
                        break;
                    case ButtonType.Aim:
                        GameState.isMobileAimButtonOn = _isOn;
                        GameEvents.TriggerMobileAim(_isOn);
                        break;
                }

                UpdateIcon();
            }
        }
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        SetState(false);
    }

    private void OnEnable()
    {
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    private void OnDisable()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    void Awake()
    {
        Debug.Log($"[IconToggle] Awake on {gameObject.name}");

        button = GetComponent<Button>();
        if (button == null)
        {
            Debug.LogError("[IconToggle] No Button component found!");
            return;
        }

        button.onClick.AddListener(OnClick);
        Debug.Log("[IconToggle] Click listener added");

        // Validate references
        if (iconImage == null)
            Debug.LogWarning("[IconToggle] Icon Image reference is not assigned!");
        if (offSprite == null)
            Debug.LogWarning("[IconToggle] Off Sprite is not assigned!");
        if (onSprite == null)
            Debug.LogWarning("[IconToggle] On Sprite is not assigned!");

        UpdateIcon();
    }

    void OnClick()
    {
        Debug.Log($"[IconToggle] Button clicked! Current state: {_isOn}");
        IsOn = !IsOn;
    }

    void UpdateIcon()
    {
        if (iconImage == null)
        {
            Debug.LogError("[IconToggle] Cannot update icon: iconImage is null");
            return;
        }

        Sprite newSprite = _isOn ? onSprite : offSprite;
        if (newSprite == null)
        {
            Debug.LogError($"[IconToggle] Sprite for state '{(_isOn ? "On" : "Off")}' is null!");
            return;
        }

        iconImage.sprite = newSprite;
        Debug.Log($"[IconToggle] Icon sprite updated to: {newSprite.name}");
    }

    // Optional: test via Inspector
    void OnValidate()
    {
        if (iconImage != null)
        {
            iconImage.sprite = _isOn ? onSprite : offSprite;
        }
    }

    public void SetState(bool state)
    {
        IsOn = state;
    }
}
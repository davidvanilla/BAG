using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

public class GamePlayUIData : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI amoCount;
    [SerializeField] private GameObject health;
    [SerializeField] private TextMeshProUGUI pickupText;
    [SerializeField] private GameObject pickupButton;

    private Player player;
    private Gun _currentGun;

    private Slider healthSlider;
    private Image healthFill;
    private TextMeshProUGUI healthCount;
    private TextMeshProUGUI healthCountExtra;

    private void Awake()
    {
        // Get references early, safe to do in Awake
        player = GameObject.FindGameObjectWithTag("Player")?.GetComponent<Player>();

        if (health != null)
        {
            healthSlider = health.GetComponent<Slider>();
            var fillObject = health.transform.Find("Fill");
            if (fillObject != null) healthFill = fillObject.GetComponent<Image>();
            var countObject = health.transform.Find("Count");
            if (countObject != null) healthCount = countObject.GetComponent<TextMeshProUGUI>();
            var countExtraObject = health.transform.Find("Extra");
            if (countExtraObject != null) healthCountExtra = countExtraObject.GetComponent<TextMeshProUGUI>();
        }
    }

    private void OnEnable()
    {
        // Only subscribe if references exist
        if (player != null)
        {
            player.UpdateHealth += SetHealth;
        }

        // Get current gun – may be null on start, safe
        if (player != null)
            _currentGun = player.GetCurrentGun();

        if (_currentGun != null)
            _currentGun.OnUpdateAmoCount += UpdateAmoCount;

        GameEvents.OnEnteredItem += OnEnteredItem;
        GameEvents.OnExitedItem += OnExitedPickupItem;
        GameEvents.OnHealthChanged += SetHealth;
        GameEvents.DestroyItem += OnGameItemDestroy;
        GameEvents.OnAmoCountChanged += UpdateAmoCount;
    }

    private void Start()
    {
        // Initial UI update (already safe because Awake already ran)
        if (player != null)
        {
            SetHealth();
            UpdateAmoCount();
        }

        // Hide pickup UI
        if (pickupText != null) pickupText.enabled = false;
        if (pickupButton != null) pickupButton.SetActive(false);
    }

    private void OnDisable()
    {
        if (player != null)
            player.UpdateHealth -= SetHealth;

        if (_currentGun != null)
            _currentGun.OnUpdateAmoCount -= UpdateAmoCount;

        GameEvents.OnEnteredItem -= OnEnteredItem;
        GameEvents.OnExitedItem -= OnExitedPickupItem;
        GameEvents.OnHealthChanged -= SetHealth;
        GameEvents.DestroyItem -= OnGameItemDestroy;
        GameEvents.OnAmoCountChanged -= UpdateAmoCount;
    }

    private void OnGameItemDestroy(GameObject obj)
    {
        if (player != null)
        {
            player.SetNearItem(ItemType.None);
            player.SetItemPrefab(null);
            player.SetRiffleType(RiffleType.None);
        }
        if (pickupText != null) pickupText.enabled = false;
        if (pickupButton != null) pickupButton.SetActive(false);
        if (obj != null) Destroy(obj);
    }

    public void OnExitedPickupItem()
    {
        if (player != null)
        {
            player.SetNearItem(ItemType.None);
            player.SetItemPrefab(null);
            player.SetRiffleType(RiffleType.None);
        }
        if (pickupText != null) pickupText.enabled = false;
        if (pickupButton != null) pickupButton.SetActive(false);
    }

    public void OnEnteredItem()
    {
        if (pickupText != null) pickupText.enabled = true;
        if (pickupButton != null) pickupButton.SetActive(true);
    }

    public void UpdateAmoCount()
    {
        // Refresh gun reference in case it was picked up after start
        if (player != null)
            _currentGun = player.GetCurrentGun();

        if (_currentGun != null && amoCount != null)
            amoCount.text = $"{_currentGun.GetCurrentAmo()} / {_currentGun.GetCarriedAmo()}";
    }

    public void SetHealth()
    {
        if (player == null) return;
        if (healthSlider != null) healthSlider.value = player.GetHealth();
        if (healthCount != null) healthCount.text = $"{player.GetHealth()}";
        if (healthCountExtra != null) healthCountExtra.text = $"{player.GetExtraHealth()}";
    }
}
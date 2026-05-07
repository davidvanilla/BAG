using System;
using System.Collections;
using Assets.Scripts;
using Unity.Cinemachine;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class Player : MonoBehaviour
{
    private InputSystem_Actions _playerControlls;
    private Vector2 _moveInput;
    private float _moveSpeed = 2f;
    private Animator _animator;
    [SerializeField] private float _rotationSpeed = 10f;
    private Transform _camera;
    [SerializeField] public String Name;
    private bool _isSprinting;
    [SerializeField] private float _walkSpeed = 2f;
    [SerializeField] private float _sprintSpeed = 10f;

    private bool _isVaulting;
    [SerializeField] private float _vaultDuration = 1.5f;
    private bool _isAiming = false;
    private CinemachineCamera _virtualCamera;
    [SerializeField] private float _normalFOV = 24f;
    [SerializeField] private float _aimFOV = 10f;
    [SerializeField] private float _zoomSpeed = 10f;

    [SerializeField] private float _normalRadius = 5f;
    [SerializeField] private float _aimRadius = 2f;

    private CinemachineOrbitalFollow _orbitalFollow;

    [Header("Weapon")]
    [SerializeField] private Gun _currentGun;
    [SerializeField] private GameObject playerRightHand;
    [SerializeField] private RawImage _crosshairImage;
    private bool hasRiffle = false;
    [SerializeField] private Image bloodMark;

    private Vector3 _aimPoint;
    private float _nextFireTime;
    [SerializeField] private float _jumpForwardForce = 5f;
    [SerializeField] private float _jumpUpwardForce = 8f;
    [Header("Ground Check")]
    [SerializeField] private LayerMask _groundLayer;
    private float _groundCheckDistance = 0.1f;
    private float _groundCheckRadius = 0.40f;

    [Header("Sound")]
    [SerializeField] private AudioSource playerAudio;
    [SerializeField] private AudioClip healClip;
    [SerializeField] private AudioClip pickupClip;

    private CapsuleCollider capsuleCollider;
    private bool isGrounded;

    private int defaultHealth = 100;
    private int currentHealth;
    private int extraHealth = 0;

    [SerializeField] private Image bloodOverlay;
    private float bloodFadeDuration = 0.5f;
    private float maxBloodAlpha = 0.6f;

    public float damageCooldown = 0.5f;
    private float lastDamageTime;
    private bool isDead = false;

    private Coroutine lowHealthFlashCoroutine;
    private Coroutine damageFlashCoroutine;
    public event Action UpdateHealth;

    public ItemType nearItem;
    private RiffleType riffleType;
    public GameObject nearItemPrefab;

    private HitReaction hitReaction;
    private int zombieHandLayer;
    private bool _isReloading;
    private Coroutine _reloadCoroutine;

    // ------------------ CHANGED: Character Controller instead of Rigidbody ------------------
    private CharacterController _characterController;
    private Vector3 _desiredMoveDirection;
    private float _desiredMoveSpeed;
    private Quaternion _targetRotation;

    // Gravity and jump handling for Character Controller
    private Vector3 _velocity;
    [SerializeField] private float _gravity = -9.81f;
    [SerializeField] private float _groundStickForce = -2f; // small downward force when grounded to stick to slopes
    // -----------------------------------------------------------------------------------------
    private bool isFirePosition = false;

    private void Awake()
    {
        Debug.Log("Awake called");
        _playerControlls = new InputSystem_Actions();
        _animator = GetComponentInChildren<Animator>();
        capsuleCollider = GetComponent<CapsuleCollider>();

        // ------------------ CHANGED: Get CharacterController ------------------
        _characterController = GetComponent<CharacterController>();
        if (_characterController == null)
        {
            Debug.LogError("CharacterController component missing! Please add one.");
        }
        // ---------------------------------------------------------------------

        if (_camera == null)
        {
            Camera mainCam = Camera.main;
            if (mainCam != null)
                _camera = mainCam.transform;
            else
                Debug.LogError("No camera found! Make sure your camera is tagged 'MainCamera'.");
        }
        if (_virtualCamera == null)
        {
            _virtualCamera = FindFirstObjectByType<CinemachineCamera>();
            if (_virtualCamera == null)
                Debug.LogError("No CinemachineCamera found in scene!");
        }

        if (_virtualCamera != null)
        {
            _orbitalFollow = _virtualCamera.GetComponent<CinemachineOrbitalFollow>();
            if (_orbitalFollow == null)
                Debug.LogError("No OrbitalFollow component on the virtual camera!");
        }

        //_crosshairImage.enabled = false;

        // ------------------ REMOVED: Rigidbody initialization ------------------
        // _rigidbody = GetComponent<Rigidbody>();
        // _rigidbody.freezeRotation = true;
        // -----------------------------------------------------------------------
    }

    private void Start()
    {
        currentHealth = defaultHealth;
        //Application.targetFrameRate = Screen.currentResolution.refreshRate;
        //UpdateHealth?.Invoke();
        bloodMark.enabled = false;
        Debug.Log($" blood mark {bloodMark.IsActive()}");
        hitReaction = GetComponent<HitReaction>();
        zombieHandLayer = LayerMask.NameToLayer("ZombieHand");
        _targetRotation = transform.rotation;

        
    }

    private void OnEnable()
    {
        _playerControlls.Enable();
        _playerControlls.Player.Move.performed += OnMovePerformed;
        _playerControlls.Player.Move.canceled += OnMoveCanceled;
        _playerControlls.Player.Sprint.performed += OnSprintPerformed;
        _playerControlls.Player.Sprint.canceled += OnSprintCanceled;
        _playerControlls.Player.Aim.performed += OnAimPerformed;
        _playerControlls.Player.Aim.canceled += OnAimCanceled;
        _playerControlls.Player.Fire.performed += OnFire;
        _playerControlls.Player.Fire.canceled += OnFireCancelled;
        _playerControlls.Player.Reload.performed += OnReload;
        _playerControlls.Player.Jump.performed += OnJump;
        _playerControlls.Player.Heal.performed += OnHeal;

        GameEvents.SetSprint += OnSetSprint;
        GameEvents.MobileAim += OnSetMobileAim;
        GameEvents.Fire += OnMobileFire;
        GameEvents.CancelFire += OnMobileCancelFire;
        GameEvents.Reload += OnMobileReload;
        GameEvents.Heal += OnMobileHeal;
        GameEvents.Jump += OnMobileJump;
    }

    private void OnDisable()
    {
        _playerControlls.Player.Move.performed -= OnMovePerformed;
        _playerControlls.Player.Move.canceled -= OnMoveCanceled;
        _playerControlls.Player.Sprint.performed -= OnSprintPerformed;
        _playerControlls.Player.Sprint.canceled -= OnSprintCanceled;
        _playerControlls.Player.Aim.performed -= OnAimPerformed;
        _playerControlls.Player.Aim.canceled -= OnAimCanceled;
        _playerControlls.Player.Fire.performed -= OnFire;
        _playerControlls.Player.Fire.canceled -= OnFireCancelled;
        _playerControlls.Player.Jump.canceled -= OnJump;
        _playerControlls.Player.Heal.canceled -= OnHeal;


        GameEvents.SetSprint -= OnSetSprint;
        GameEvents.MobileAim -= OnSetMobileAim;
        GameEvents.Fire -= OnMobileFire;
        GameEvents.CancelFire -= OnMobileCancelFire;
        GameEvents.Reload -= OnMobileReload;
        GameEvents.Heal -= OnMobileHeal;

        _playerControlls.Disable();
    }

    // ------------------ CHANGED: Jump now uses CharacterController velocity ------------------
    private void OnJump(InputAction.CallbackContext context)
    {
        Jump(); 
    }

    private void Jump()
    {
        if (_characterController.isGrounded)
        {
            _animator.SetTrigger("Jump");

            // Apply jump velocity (upward + forward)
            _velocity.y = Mathf.Sqrt(_jumpUpwardForce * -1f * _gravity);

            // Optional: add forward impulse (we can apply it as part of movement this frame)
            // Since CharacterController.Move handles all movement, we'll apply forward boost manually:
            Vector3 forwardBoost = transform.forward * _jumpForwardForce;
            // We'll apply it as an immediate movement to avoid needing extra velocity component
            _characterController.Move(forwardBoost * Time.deltaTime);
        }
    }

    private void OnMobileJump()
    {
        Jump();
    }
    // -----------------------------------------------------------------------------------------

    private void OnAimPerformed(InputAction.CallbackContext context)
    {
        //if (_isReloading) CancelReload();
        //_isAiming = true;
        //_currentGun.UpdateAiming(true);
        //_crosshairImage.enabled = true;
        //_animator.SetBool("Aim", _isAiming);
        //Debug.Log($"Mouse clicked {_isAiming}");
        //_isSprinting = false;
        //_animator.SetBool("Sprint", false);

        Aim();
    }

    public void Aim()
    {
        if (_isReloading) CancelReload();
        _isAiming = true;
        _isSprinting = false; 
        if(_currentGun)
            _currentGun.UpdateAiming(true);
        _crosshairImage.enabled = true;
        _animator.SetBool("Aim", true);
        _animator.SetBool("Sprint", false);
    }

    public void CancelAim()
    {
        
        _currentGun.UpdateAiming(false);
        //_crosshairImage.enabled = false;
        _isAiming = false;
        // If the user still has the sprint toggle on, re-enable sprint
        _isSprinting = GameState.isMobileSprintButtonOn;  // read from your global state
        _animator.SetBool("Aim", false);
        _animator.SetBool("Sprint", _isSprinting && _moveInput.magnitude > 0.01f);
    }

    public void OnSetMobileAim(bool aim)
    {
        if (aim)
        {
            Aim();
        }
        else
        {
            CancelAim();
        }
    }

    private void OnAimCanceled(InputAction.CallbackContext context)
    {
        //Debug.Log("Aim cancelled");
        //_currentGun.UpdateAiming(false);
        //_crosshairImage.enabled = false;
        //_isAiming = false;
        //_animator.SetBool("Aim", _isAiming);
        CancelAim();
    }

    private void OnFire(InputAction.CallbackContext context)
    {
        //FaceCameraForward();
       Fire();
    }

    private void Fire()
    {

        Debug.Log("Fire performed");
        //if (!_isAiming) return;
        if(_currentGun)
            _currentGun.Fire();
    }

    public  void OnMobileFire()
    {
        //FaceCameraForward();
        isFirePosition = true;
        _animator.SetBool("Aim", true);
        _animator.SetBool("Sprint", false);

        Fire();
    }

    public  void OnMobileCancelFire()
    {
        isFirePosition = false;
        _animator.SetBool("Aim", false);
        _animator.SetBool("Sprint", GameState.isMobileSprintButtonOn);
        CancelFire();
    }

    private void OnFireCancelled(InputAction.CallbackContext context)
    {
      CancelFire();
    }

    private void CancelFire()
    {
        _currentGun.StopFire();
    }

    private void OnReload(InputAction.CallbackContext context)
    {
        //if (_isAiming) return;
        //if (_isSprinting) return;
        //if (_currentGun.GetCarriedAmo() <= 0) return;
        //if (_currentGun.GetCurrentAmo() == _currentGun.GetMaxAmo()) return;

        //_animator.SetBool("Reload", true);
        //_isReloading = true;
        //_currentGun.StartReload();
        //if (_reloadCoroutine != null) StopCoroutine(_reloadCoroutine);
        //_reloadCoroutine = StartCoroutine(ReloadRoutine());

        DoReload();
    }

    private void DoReload()
    {
        if (_isAiming) return;
        if (_isSprinting) return;
        if (_currentGun.GetCarriedAmo() <= 0) return;
        if (_currentGun.GetCurrentAmo() == _currentGun.GetMaxAmo()) return;

        _animator.SetBool("Reload", true);
        _isReloading = true;
        _currentGun.StartReload();
        if (_reloadCoroutine != null) StopCoroutine(_reloadCoroutine);
        _reloadCoroutine = StartCoroutine(ReloadRoutine());
    }

    private void OnMobileReload()
    {
        CancelAim();
        _isSprinting = false;
        DoReload();

    }

    private void RestoreMobileStateBeforeReload()
    {
        _isSprinting = GameState.isMobileSprintButtonOn;
        if (GameState.isMobileAimButtonOn)
        {
            Aim();
        }
    }

    public void OnReloadSound()
    {
        if (_currentGun != null)
            _currentGun.PlayReloadSound();
    }

    private void FaceCameraForward()
    {
        if (_camera == null) return;
        Vector3 forward = Vector3.ProjectOnPlane(_camera.forward, Vector3.up).normalized;
        if (forward.sqrMagnitude > 0.001f)
            transform.rotation = Quaternion.LookRotation(forward);
    }

    private IEnumerator ReloadRoutine()
    {
        float reloadTime = _currentGun.GetReloadTime();
        float elapsed = 0f;
        while (elapsed < reloadTime)
        {
            if (_isSprinting || _isAiming)
            {
                CancelReload();
                yield break;
            }
            elapsed += Time.deltaTime;
            yield return null;
        }
        _animator.SetBool("Reload", false);
        _isReloading = false;
        _reloadCoroutine = null;
        RestoreMobileStateBeforeReload();
    }

    private void CancelReload()
    {
        if (!_isReloading) return;
        if (_reloadCoroutine != null)
        {
            StopCoroutine(_reloadCoroutine);
            _reloadCoroutine = null;
        }
        _animator.SetBool("Reload", false);
        _isReloading = false;
        //RestoreMobileStateBeforeReload();
    }

    // ------------------ REMOVED: OnJumpPerformed (duplicate) ------------------
    // This method existed but wasn't used. Kept vault logic separate.
    // -------------------------------------------------------------------------

    void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.layer == zombieHandLayer)
        {
            if (Time.time - lastDamageTime >= damageCooldown)
            {
                TakeZombieDamage();
                lastDamageTime = Time.time;
            }
        }
    }

    public bool GetIsDead() => isDead;

    public void TakeZombieDamage()
    {
        currentHealth -= 10;
        Debug.Log($"current player health {currentHealth}");
        if (currentHealth < 90)
        {
            if (bloodOverlay != null)
            {
                if (damageFlashCoroutine != null)
                    StopCoroutine(damageFlashCoroutine);
                damageFlashCoroutine = StartCoroutine(ShowBloodEffect());
            }
        }
        if (currentHealth <= 0)
        {
            isDead = true;
            if (hasRiffle)
                _animator.SetTrigger("Die1");
            else
                _animator.SetTrigger("DieNW");
        }
        GameEvents.TriggerHealthChanged();
    }

    public void TakeGunDamage()
    {
        hitReaction.TriggerHitReaction(0.5f);
        currentHealth -= 10;
        Debug.Log($"current player health {currentHealth}");
        StartCoroutine(ShowBloodMark());
        if (currentHealth < 20)
        {
            if (bloodOverlay != null)
            {
                if (damageFlashCoroutine != null)
                    StopCoroutine(damageFlashCoroutine);
                damageFlashCoroutine = StartCoroutine(ShowBloodEffect());
            }
        }
        if (currentHealth <= 0)
        {
            isDead = true;
            if (hasRiffle)
                _animator.SetTrigger("Die1");
            else
                _animator.SetTrigger("DieNW");
        }
        GameEvents.TriggerHealthChanged();
    }

    private IEnumerator ShowBloodMark()
    {
        float elapsed = 0f;
        while (elapsed < bloodFadeDuration)
        {
            elapsed += Time.deltaTime;
            bloodMark.enabled = true;
            yield return null;
        }
        bloodMark.enabled = false;
    }

    private IEnumerator ShowBloodEffect()
    {
        Color color = bloodOverlay.color;
        color.a = maxBloodAlpha;
        bloodOverlay.color = color;
        float elapsed = 0f;
        while (elapsed < bloodFadeDuration)
        {
            elapsed += Time.deltaTime;
            float alpha = Mathf.Lerp(maxBloodAlpha, 0f, elapsed / bloodFadeDuration);
            color.a = alpha;
            bloodOverlay.color = color;
            yield return null;
        }
        color.a = 0f;
        bloodOverlay.color = color;
    }

    private IEnumerator PlayVault()
    {
        _isVaulting = true;
        _animator.SetBool("Vault", true);
        Vector3 startPos = transform.position;
        Vector3 endPos = startPos + transform.forward * 4f;
        float time = 0f;
        while (time < _vaultDuration)
        {
            time += Time.deltaTime;
            float t = time / _vaultDuration;
            Vector3 horizontal = Vector3.Lerp(startPos, endPos, t);
            float height = Mathf.Sin(t * Mathf.PI) * 0.1f;
            transform.position = horizontal + Vector3.up * height;
            yield return null;
        }
        transform.position = endPos;
        _animator.SetBool("Vault", false);
        _isVaulting = false;
    }

    private void OnSprintPerformed(InputAction.CallbackContext context)
    {
        _isSprinting = true;
        if (_isReloading) CancelReload();
    }

    private void OnSetSprint(bool isSprint)
    {
        _isSprinting = isSprint;
            
        if (_isReloading) CancelReload();
    }

    private void OnSprintCanceled(InputAction.CallbackContext context)
    {
        _isSprinting = false;
    }

    private void OnMovePerformed(InputAction.CallbackContext context)
    {
        _moveInput = context.ReadValue<Vector2>();
    }

    private void OnMoveCanceled(InputAction.CallbackContext context)
    {
        _moveInput = Vector2.zero;
    }

    private IEnumerator FlashBloodEffect()
    {
        while (true)
        {
            float elapsed = 0f;
            float fadeDuration = 0.2f;
            while (elapsed < fadeDuration)
            {
                elapsed += Time.deltaTime;
                float alpha = Mathf.Lerp(0f, maxBloodAlpha, elapsed / fadeDuration);
                Color c = bloodOverlay.color;
                c.a = alpha;
                bloodOverlay.color = c;
                yield return null;
            }
            yield return new WaitForSeconds(0.5f);
            elapsed = 0f;
            while (elapsed < fadeDuration)
            {
                elapsed += Time.deltaTime;
                float alpha = Mathf.Lerp(maxBloodAlpha, 0f, elapsed / fadeDuration);
                Color c = bloodOverlay.color;
                c.a = alpha;
                bloodOverlay.color = c;
                yield return null;
            }
            yield return new WaitForSeconds(0.8f);
        }
    }

    private void Update()
    {
        isGrounded = _characterController.isGrounded;

        // ---------------- CAMERA ZOOM ----------------
        if (_orbitalFollow != null)
        {
            float targetRadius = _isAiming ? _aimRadius : _normalRadius;
            _orbitalFollow.Radius = Mathf.Lerp(
                _orbitalFollow.Radius,
                targetRadius,
                Time.deltaTime * _zoomSpeed
            );
        }

        // ---------------- CAMERA RELATIVE MOVEMENT ----------------
        Vector3 camForward = _camera.forward;
        Vector3 camRight = _camera.right;
        camForward.y = 0;
        camRight.y = 0;
        camForward.Normalize();
        camRight.Normalize();


        // set player move speed
        _moveSpeed = _isSprinting ? _sprintSpeed : _walkSpeed;
        if (_isAiming)
        {
            _moveSpeed = _walkSpeed;
        }
        if (_isReloading)
        {
            _moveSpeed = 0;
        }

        _desiredMoveDirection =
            camForward * _moveInput.y +
            camRight * _moveInput.x;

        // 🔥 FIX: prevent micro jitter from tiny input noise
        if (_desiredMoveDirection.magnitude < 0.1f)
            _desiredMoveDirection = Vector3.zero;

        _desiredMoveSpeed = _moveSpeed;

        // ---------------- ANIMATION ----------------
        float speed = _moveInput.magnitude;
        bool isMoving = speed > 0.01f;

        _animator.SetFloat("Walk", speed);

        _animator.SetBool("Sprint",
            _isSprinting && !_isAiming && isMoving);

        // ---------------- GRAVITY ----------------
        if (isGrounded && _velocity.y < 0)
            _velocity.y = _groundStickForce;

        _velocity.y += _gravity * Time.deltaTime;

        // ---------------- MOVEMENT ----------------
        Vector3 move =
            (_desiredMoveDirection * _desiredMoveSpeed
            + _velocity) * Time.deltaTime;

        
        _characterController.Move(move);
    }
    void OnAnimatorMove()
    {
        // Prevent root motion from interfering with CharacterController + rotation
    }

    private void LateUpdate()
    {
        if (_camera == null) return;
        Vector3 forward = Vector3.ProjectOnPlane(_camera.forward, Vector3.up);

        if (forward.sqrMagnitude < 0.001f)
            return;

        forward.Normalize();

        if (_isAiming || isFirePosition)
        {
            // Aim locks straight to camera forward
            transform.rotation = Quaternion.Slerp(
                transform.rotation,
                Quaternion.LookRotation(forward),
                Time.deltaTime * 20f   // very fast, almost instantaneous
            );
            return;
        }

        if (_desiredMoveDirection.sqrMagnitude > 0.01f)
        {
            // Rotate smoothly towards movement direction
            Vector3 moveDir = _desiredMoveDirection.normalized;
            transform.rotation = Quaternion.Slerp(
                transform.rotation,
                Quaternion.LookRotation(moveDir),
                _rotationSpeed * Time.deltaTime
            );
        }
    }

    private void FixedUpdate()
    {
        // ------------------ CHANGED: Rotation using transform (not Rigidbody) ------------------
        //if (_targetRotation != null)
        //{
        //    transform.rotation = Quaternion.Slerp(
        //        transform.rotation,
        //        _targetRotation,
        //        _rotationSpeed * Time.deltaTime
        //    );
        //}
        // --------------------------------------------------------------------------------------

        // ------------------ CHANGED: Movement using CharacterController ------------------
        //if (_desiredMoveDirection.sqrMagnitude > 0.01f)
        //{
        //    Vector3 move = _desiredMoveDirection * _desiredMoveSpeed * Time.deltaTime;
        //    // Combine with vertical velocity (gravity/jump)
        //    move += _velocity * Time.deltaTime;
        //    _characterController.Move(move);
        //}
        //else
        //{
        //    // Still apply gravity when not moving horizontally
        //    _characterController.Move(_velocity * Time.deltaTime);
        //}
        // ------------------------------------------------------------------------------------
    }

    public void HandleAnimatorIK(int layerIndex)
    {
        //Debug.Log("OnAnimatorIK called. Layer: " + layerIndex);
        if (!_isAiming || _currentGun == null) return;

        Vector3 lookAtPosition = _currentGun.AimPoint();
        //Debug.Log($" aim look poisiton {lookAtPosition}");
        // Increase body weight to 0.8 for noticeable spine lean
        _animator.SetLookAtWeight(1f, 0.3f, 0.8f, 1f, 0.5f);
        _animator.SetLookAtPosition(lookAtPosition);
    }

    // ---------- All other methods (Gun, Health, Inventory, etc.) remain completely unchanged ----------
    public Gun GetCurrentGun() => _currentGun;
    public GameObject GetCurrentGunObject() => _currentGun.gameObject;
    public void SetCurrentGun(Gun newGun) { _currentGun = newGun; GameEvents.TriggerAmoCountChanged(); }
    public void SetRiffleStateAnimation() { hasRiffle = true; _animator.SetBool("HasRiffle", true); }
    public bool GetHasRiffle() => hasRiffle;
    public int GetHealth() => currentHealth;
    public int GetExtraHealth() => extraHealth;
    public void SetNearItem(ItemType itemType) => nearItem = itemType;
    public ItemType GetNearItem() => nearItem;
    public void SetRiffleType(RiffleType type) => riffleType = type;
    public RiffleType GetRiffleType() => riffleType;
    public void SetItemPrefab(GameObject prefab) => nearItemPrefab = prefab;
    public GameObject GetItemPrefab() => nearItemPrefab;
    public void AddExtraHealth(int amount) { if (extraHealth >= 100) return; extraHealth += amount; }
    public void Heal()
    {
        currentHealth += extraHealth;
        extraHealth = 0;
        UpdateHealth?.Invoke();
    }
    private void OnHeal(InputAction.CallbackContext context)
    {
        //if (extraHealth <= 0) return;
        //Heal();
        //playerAudio.PlayOneShot(healClip);
        DoHeal();
    }

    private void DoHeal()
    {
        if (extraHealth <= 0) return;
        Heal();
        playerAudio.PlayOneShot(healClip);
    }

    private void OnMobileHeal()
    {
        DoHeal();
    }
    public void PlayPickup() => playerAudio.PlayOneShot(pickupClip);
    public GameObject GetPlayerRightHand() => playerRightHand;
    public void AddCarriedAmo(int amount)
    {
        if (_currentGun == null) return;
        _currentGun.AddCarriedAmmo(amount);
    }
}
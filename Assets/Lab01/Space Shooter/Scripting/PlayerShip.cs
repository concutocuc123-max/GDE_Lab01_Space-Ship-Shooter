using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.EventSystems;
namespace Lab01
{
    public class PlayerShip : MonoBehaviour
    {
        [Header("Movement & Bounds")]
        [SerializeField] private InputActionReference _moveAction;
        [SerializeField] private float _moveSpeed = 8f;
        [SerializeField] private float _screenPadding = 0.8f;

        [Header("Combat")]
        [SerializeField] private GameObject _bulletPrefab;
        [SerializeField] private Transform _muzzle;
        [SerializeField] private float _fireRate = 5f;
        [SerializeField] private float _hitRadius = 0.7f;
        [SerializeField] private AudioClip _shootClip;
        [SerializeField] private float _shootVolume = 0.5f;

        [Header("Damage & Invincibility")]
        [SerializeField] private float _invincibilityDuration = 2f;
        [SerializeField] private float _blinkInterval = 0.12f;
        [SerializeField] private GameObject _explosionPrefab;
        [SerializeField] private AudioClip _explosionClip;
        [SerializeField] private AudioClip _hitClip;
        [SerializeField] private float _explosionVolume = 0.9f;

        private Camera _mainCamera;
        private Renderer[] _renderers;
        private Coroutine _invincibilityRoutine;
        private float _nextFireTime;
        private bool _isInvincible;
        private bool _isAlive = true;

        public float HitRadius => _hitRadius;
        public bool IsInvincible => _isInvincible;
        public bool IsAlive => _isAlive;

        private void Awake()
        {
            _mainCamera = Camera.main;
            _renderers = GetComponentsInChildren<Renderer>();
        }

        private void OnEnable()
        {
            if (_moveAction != null && _moveAction.action != null)
            {
                _moveAction.action.Enable();
            }
        }

        private void OnDisable()
        {
            SetRenderersVisible(true);
        }

        private void Update()
        {
            if (!_isAlive) return;
            if (GameManager.Instance != null)
            {
                if (GameManager.Instance.State != GameState.Playing || GameManager.Instance.IsPaused)
                {
                    return;
                }
            }

            Move();
            AimAtMouse();
            HandleShooting();
        }

        private void Move()
        {
            Vector2 moveInput = ReadMoveInput();
            Vector3 direction = new Vector3(moveInput.x, 0f, moveInput.y);
            if (direction.sqrMagnitude > 1f)
            {
                direction.Normalize();
            }

            Vector3 nextPosition = transform.position + direction * (_moveSpeed * Time.deltaTime);
            if (GameManager.Instance != null)
            {
                nextPosition = GameManager.Instance.Bounds.ClampPosition(nextPosition, _screenPadding);
            }

            transform.position = nextPosition;
        }

        private Vector2 ReadMoveInput()
        {
            if (_moveAction != null && _moveAction.action != null)
            {
                return _moveAction.action.ReadValue<Vector2>();
            }

            Keyboard keyboard = Keyboard.current;
            if (keyboard == null) return Vector2.zero;

            float horizontal = 0f;
            float vertical = 0f;
            if (keyboard.aKey.isPressed || keyboard.leftArrowKey.isPressed) horizontal -= 1f;
            if (keyboard.dKey.isPressed || keyboard.rightArrowKey.isPressed) horizontal += 1f;
            if (keyboard.sKey.isPressed || keyboard.downArrowKey.isPressed) vertical -= 1f;
            if (keyboard.wKey.isPressed || keyboard.upArrowKey.isPressed) vertical += 1f;
            return new Vector2(horizontal, vertical);
        }

        private void AimAtMouse()
        {
            Mouse mouse = Mouse.current;
            if (mouse == null || _mainCamera == null) return;

            Vector2 mouseScreen = mouse.position.ReadValue();
            float distanceToPlane = Mathf.Abs(_mainCamera.transform.position.y - transform.position.y);
            Vector3 worldPoint = _mainCamera.ScreenToWorldPoint(new Vector3(mouseScreen.x, mouseScreen.y, distanceToPlane));
            worldPoint.y = transform.position.y;

            Vector3 lookDirection = worldPoint - transform.position;
            if (lookDirection.sqrMagnitude > 0.001f)
            {
                transform.rotation = Quaternion.LookRotation(lookDirection.normalized, Vector3.up);
            }
        }

        private void HandleShooting()
        {
            if (EventSystem.current != null && EventSystem.current.IsPointerOverGameObject())
            {
                return;
            }

            Mouse mouse = Mouse.current;
            if (mouse == null || !mouse.leftButton.isPressed) return;
            if (Time.time < _nextFireTime) return;

            Fire();
            float fireDelay = _fireRate > 0f ? 1f / _fireRate : 0.2f;
            _nextFireTime = Time.time + fireDelay;
        }
        private void Fire()
        {
            if (_bulletPrefab == null) return;

            Vector3 spawnPosition = _muzzle != null ? _muzzle.position : transform.position;
            Quaternion spawnRotation = _muzzle != null ? _muzzle.rotation : transform.rotation;
            Instantiate(_bulletPrefab, spawnPosition, spawnRotation);

            if (_shootClip != null)
            {
                AudioSource.PlayClipAtPoint(_shootClip, spawnPosition, _shootVolume);
            }
        }

        public void TakeHit()
        {
            if (!_isAlive || _isInvincible) return;

            if (_hitClip != null)
            {
                AudioSource.PlayClipAtPoint(_hitClip, transform.position, _explosionVolume);
            }

            if (GameManager.Instance != null)
            {
                GameManager.Instance.LoseLife();
            }

            if (_isAlive)
            {
                if (_invincibilityRoutine != null)
                {
                    StopCoroutine(_invincibilityRoutine);
                }
                _invincibilityRoutine = StartCoroutine(InvincibilityRoutine());
            }
        }

        public void Explode()
        {
            if (!_isAlive) return;
            _isAlive = false;

            if (_invincibilityRoutine != null)
            {
                StopCoroutine(_invincibilityRoutine);
            }

            if (_explosionPrefab != null)
            {
                Instantiate(_explosionPrefab, transform.position, Quaternion.identity);
            }

            if (_explosionClip != null)
            {
                AudioSource.PlayClipAtPoint(_explosionClip, transform.position, _explosionVolume);
            }

            gameObject.SetActive(false);
        }

        private IEnumerator InvincibilityRoutine()
        {
            _isInvincible = true;
            float elapsed = 0f;
            bool isVisible = true;

            while (elapsed < _invincibilityDuration)
            {
                isVisible = !isVisible;
                SetRenderersVisible(isVisible);
                yield return new WaitForSeconds(_blinkInterval);
                elapsed += _blinkInterval;
            }

            SetRenderersVisible(true);
            _isInvincible = false;
            _invincibilityRoutine = null;
        }

        private void SetRenderersVisible(bool isVisible)
        {
            if (_renderers == null) return;
            for (int i = 0; i < _renderers.Length; i++)
            {
                if (_renderers[i] != null)
                {
                    _renderers[i].enabled = isVisible;
                }
            }
        }
    }
}
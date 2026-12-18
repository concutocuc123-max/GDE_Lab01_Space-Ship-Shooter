using DG.Tweening;
using Lab01;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Lab02
{
    public class GameHudScreen : MonoBehaviour
    {
        [Header("HUD Elements")]
        [SerializeField] private Image _healthFill;
        [SerializeField] private TMP_Text _healthTxt;
        [SerializeField] private TMP_Text _scoreTxt;
        [SerializeField] private TMP_Text _timeTxt;
        [SerializeField] private Button _pauseBtn;

        [Header("Popups")]
        [SerializeField] private PausePopup _pausePopup;
        [SerializeField] private ResultPopup _resultPopup;

        private float _elapsedTime;
        private int _lastDisplayedSecond = -1;
        private bool _isSubscribed;
        private Vector3 _scoreDefaultScale;

        private void Awake()
        {
            if (_pauseBtn != null) _pauseBtn.onClick.AddListener(OnPressPauseBtn);
            if (_scoreTxt != null) _scoreDefaultScale = _scoreTxt.rectTransform.localScale;
        }

        private void Start()
        {
            if (_pausePopup != null) _pausePopup.gameObject.SetActive(false);
            if (_resultPopup != null) _resultPopup.gameObject.SetActive(false);

            SubscribeGameEvents();
            InitializeHudValues();
        }

        private void Update()
        {
            if (GameManager.Instance == null) return;
            if (GameManager.Instance.State != GameState.Playing || GameManager.Instance.IsPaused) return;

            _elapsedTime += Time.deltaTime;
            int currentSecond = Mathf.FloorToInt(_elapsedTime);
            if (currentSecond != _lastDisplayedSecond)
            {
                _lastDisplayedSecond = currentSecond;
                UpdateTimeDisplay(currentSecond);
            }
        }

        private void OnDestroy()
        {
            UnsubscribeGameEvents();
            if (_pauseBtn != null) _pauseBtn.onClick.RemoveListener(OnPressPauseBtn);
            if (_scoreTxt != null) _scoreTxt.rectTransform.DOKill();
            if (_healthFill != null) _healthFill.DOKill();
        }

        private void SubscribeGameEvents()
        {
            if (_isSubscribed || GameManager.Instance == null) return;

            GameManager.Instance.onScoreChanged += OnScoreChangedEvent;
            GameManager.Instance.onLivesChanged += OnLivesChangedEvent;
            GameManager.Instance.onGameOver += OnGameOverEvent;
            _isSubscribed = true;
        }

        private void UnsubscribeGameEvents()
        {
            if (!_isSubscribed || GameManager.Instance == null) return;

            GameManager.Instance.onScoreChanged -= OnScoreChangedEvent;
            GameManager.Instance.onLivesChanged -= OnLivesChangedEvent;
            GameManager.Instance.onGameOver -= OnGameOverEvent;
            _isSubscribed = false;
        }

        private void InitializeHudValues()
        {
            if (GameManager.Instance == null) return;

            if (_scoreTxt != null)
            {
                _scoreTxt.text = $"SCORE: {GameManager.Instance.Score}";
            }

            UpdateHealthDisplay(GameManager.Instance.Lives, false);
            UpdateTimeDisplay(0);
        }

        private void OnScoreChangedEvent(int newScore)
        {
            if (_scoreTxt == null) return;

            _scoreTxt.text = $"SCORE: {newScore}";
            _scoreTxt.rectTransform.DOKill();
            _scoreTxt.rectTransform.localScale = _scoreDefaultScale;
            _scoreTxt.rectTransform.DOPunchScale(Vector3.one * 0.25f, 0.22f, 4, 0.5f)
                .SetUpdate(true);
        }

        private void OnLivesChangedEvent(int remainingLives)
        {
            UpdateHealthDisplay(remainingLives, true);
        }

        private void OnGameOverEvent()
        {
            if (_pausePopup != null && _pausePopup.gameObject.activeSelf)
            {
                _pausePopup.gameObject.SetActive(false);
            }

            if (_resultPopup != null && GameManager.Instance != null)
            {
                _resultPopup.ShowResult(GameManager.Instance.Score);
            }
        }

        private void OnPressPauseBtn()
        {
            if (GameManager.Instance == null || GameManager.Instance.State != GameState.Playing) return;

            GameManager.Instance.SetPaused(true);
            if (_pausePopup != null)
            {
                _pausePopup.Show();
            }
        }

        private void UpdateHealthDisplay(int remainingLives, bool isAnimated)
        {
            int maxLives = GameManager.Instance != null ? GameManager.Instance.MaxLives : GameManager.MAX_LIVES;
            float fillRatio = maxLives > 0 ? Mathf.Clamp01((float)remainingLives / maxLives) : 0f;

            if (_healthFill != null)
            {
                _healthFill.DOKill();
                if (isAnimated)
                {
                    _healthFill.DOFillAmount(fillRatio, 0.25f).SetEase(Ease.OutQuad).SetUpdate(true);
                }
                else
                {
                    _healthFill.fillAmount = fillRatio;
                }
            }

            if (_healthTxt != null)
            {
                _healthTxt.text = $"{remainingLives}/{maxLives}";
            }
        }

        private void UpdateTimeDisplay(int totalSeconds)
        {
            if (_timeTxt == null) return;

            int minutes = totalSeconds / 60;
            int seconds = totalSeconds % 60;
            _timeTxt.text = $"{minutes:00}:{seconds:00}";
        }
    }
}
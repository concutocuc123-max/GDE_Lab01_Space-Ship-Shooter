using System;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

namespace Lab01
{
    public class GameManager : MonoBehaviour
    {
        public const int MAX_LIVES = 3;

        public static GameManager Instance { get; private set; }

        [SerializeField] private PlayerShip _player;
        [SerializeField] private HazardSpawner _spawner;
        [SerializeField] private bool _isUsingLegacyHud = true;

        public event Action<int> onScoreChanged;
        public event Action<int> onLivesChanged;
        public event Action<bool> onPauseChanged;
        public event Action onGameOver;

        public ScreenBounds Bounds { get; private set; }
        public PlayerShip Player => _player;
        public GameState State { get; private set; } = GameState.Playing;
        public int Score { get; private set; }
        public int Lives { get; private set; } = MAX_LIVES;
        public int MaxLives => MAX_LIVES;
        public bool IsPaused { get; private set; }

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;
            Time.timeScale = 1f;
            Bounds = new ScreenBounds(Camera.main, 0f);
            Lives = MAX_LIVES;
            Score = 0;
            IsPaused = false;
            State = GameState.Playing;
        }

        private void OnEnable()
        {
            onScoreChanged += OnScoreChangedEvent;
            onLivesChanged += OnLivesChangedEvent;
            onGameOver += OnGameOverEvent;
        }

        private void OnDisable()
        {
            onScoreChanged -= OnScoreChangedEvent;
            onLivesChanged -= OnLivesChangedEvent;
            onGameOver -= OnGameOverEvent;
        }

        private void OnDestroy()
        {
            if (Instance == this)
            {
                Instance = null;
            }
            Time.timeScale = 1f;
        }

        private void Start()
        {   
            if (_player == null)
            {
                _player = FindFirstObjectByType<PlayerShip>();
            }

            if (_spawner == null)
            {
                _spawner = FindFirstObjectByType<HazardSpawner>();
            }

            Debug.Log($"[Lab01] Game Started | Score: {Score} | Lives: {Lives}");
        }

        private void Update()
        {
            if (IsPaused) return;

            Bounds.Recalculate();

            if (State == GameState.Playing)
            {
                CheckCollisions();
            }
            else if (State == GameState.GameOver && _isUsingLegacyHud)
            {
                Keyboard keyboard = Keyboard.current;
                if (keyboard != null && keyboard.rKey.wasPressedThisFrame)
                {
                    RestartGame();
                }
            }
        }

        public void SetPaused(bool isPaused)
        {
            if (State != GameState.Playing) return;
            if (IsPaused == isPaused) return;

            IsPaused = isPaused;
            Time.timeScale = IsPaused ? 0f : 1f;
            onPauseChanged?.Invoke(IsPaused);
        }

        private void CheckCollisions()
        {
            CheckPlayerBulletsVsHazards();
            CheckHazardsVsPlayer();
            CheckEnemyBulletsVsPlayer();
        }

        private void CheckPlayerBulletsVsHazards()
        {
            for (int i = Bullet.ACTIVE_BULLETS.Count - 1; i >= 0; i--)
            {
                Bullet bullet = Bullet.ACTIVE_BULLETS[i];
                if (bullet == null || !bullet.IsPlayerBullet) continue;

                for (int j = Hazard.ACTIVE_HAZARDS.Count - 1; j >= 0; j--)
                {
                    Hazard hazard = Hazard.ACTIVE_HAZARDS[j];
                    if (hazard == null || !hazard.IsAlive) continue;

                    float hitDistance = bullet.HitRadius + hazard.HitRadius;
                    if (Vector3.Distance(bullet.transform.position, hazard.transform.position) <= hitDistance)
                    {
                        hazard.TakeDamage(bullet.Damage);
                        Destroy(bullet.gameObject);
                        break;
                    }
                }
            }
        }

        private void CheckHazardsVsPlayer()
        {
            if (_player == null || !_player.IsAlive || _player.IsInvincible) return;

            for (int i = Hazard.ACTIVE_HAZARDS.Count - 1; i >= 0; i--)
            {
                Hazard hazard = Hazard.ACTIVE_HAZARDS[i];
                if (hazard == null || !hazard.IsAlive) continue;

                float hitDistance = _player.HitRadius + hazard.HitRadius;
                if (Vector3.Distance(_player.transform.position, hazard.transform.position) <= hitDistance)
                {
                    hazard.Explode(false);
                    _player.TakeHit();
                    break;
                }
            }
        }

        private void CheckEnemyBulletsVsPlayer()
        {
            if (_player == null || !_player.IsAlive || _player.IsInvincible) return;

            for (int i = Bullet.ACTIVE_BULLETS.Count - 1; i >= 0; i--)
            {
                Bullet bullet = Bullet.ACTIVE_BULLETS[i];
                if (bullet == null || bullet.IsPlayerBullet) continue;

                float hitDistance = _player.HitRadius + bullet.HitRadius;
                if (Vector3.Distance(_player.transform.position, bullet.transform.position) <= hitDistance)
                {
                    Destroy(bullet.gameObject);
                    _player.TakeHit();
                    break;
                }
            }
        }

        public void AddScore(int amount)
        {
            if (State != GameState.Playing) return;

            Score += amount;
            onScoreChanged?.Invoke(Score);
        }

        public void LoseLife()
        {
            if (State != GameState.Playing) return;

            Lives = Mathf.Max(0, Lives - 1);
            onLivesChanged?.Invoke(Lives);

            if (Lives <= 0)
            {
                TriggerGameOver();
            }
        }

        private void TriggerGameOver()
        {
            State = GameState.GameOver;
            IsPaused = false;
            Time.timeScale = 1f;

            if (_spawner != null)
            {
                _spawner.StopSpawning();
            }

            if (_player != null)
            {
                _player.Explode();
            }

            onGameOver?.Invoke();
        }

        private void RestartGame()
        {
            Time.timeScale = 1f;
            Scene activeScene = SceneManager.GetActiveScene();
            SceneManager.LoadScene(activeScene.buildIndex);
        }

        private void OnScoreChangedEvent(int newScore)
        {
            Debug.Log($"[Lab01] Score: {newScore}");
        }

        private void OnLivesChangedEvent(int remainingLives)
        {
            Debug.Log($"[Lab01] Lives remaining: {remainingLives}");
        }

        private void OnGameOverEvent()
        {
            Debug.Log($"[Lab01] GAME OVER! Final Score: {Score}. Press R to restart.");
        }

        private void OnGUI()
        {
            if (!_isUsingLegacyHud) return;

            GUIStyle hudStyle = new GUIStyle(GUI.skin.label)
            {
                fontSize = 22,
                fontStyle = FontStyle.Bold
            };
            hudStyle.normal.textColor = Color.white;

            GUI.Label(new Rect(20f, 16f, 300f, 35f), $"Score: {Score}", hudStyle);
            GUI.Label(new Rect(20f, 48f, 300f, 35f), $"Lives: {Lives}", hudStyle);

            if (State == GameState.GameOver)
            {
                GUIStyle centerStyle = new GUIStyle(hudStyle)
                {
                    fontSize = 36,
                    alignment = TextAnchor.MiddleCenter
                };
                centerStyle.normal.textColor = Color.red;

                float width = 520f;
                float height = 120f;
                Rect centerRect = new Rect((Screen.width - width) * 0.5f, (Screen.height - height) * 0.5f, width, height);
                GUI.Label(centerRect, $"GAME OVER\nFinal Score: {Score}\nPress [R] to Restart", centerStyle);
            }
        }
    }
}
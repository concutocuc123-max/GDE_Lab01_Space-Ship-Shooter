using UnityEngine;

namespace Lab01
{
    public class EnemyShip : Hazard
    {
        [SerializeField] private GameObject _bulletPrefab;
        [SerializeField] private Transform _muzzle;
        [SerializeField] private float _firstShotDelay = 1f;
        [SerializeField] private float _fireInterval = 1.8f;
        [SerializeField] private AudioClip _shootClip;
        [SerializeField] private float _shootVolume = 0.5f;

        private void Start()
        {
            InvokeRepeating(nameof(FireAtPlayer), _firstShotDelay, _fireInterval);
        }

        protected override void OnDisable()
        {
            base.OnDisable();
            CancelInvoke(nameof(FireAtPlayer));
        }

        private void FireAtPlayer()
        {
            if (_bulletPrefab == null || GameManager.Instance == null) return;
            if (GameManager.Instance.State != GameState.Playing) return;

            PlayerShip player = GameManager.Instance.Player;
            if (player == null || !player.IsAlive) return;

            Vector3 spawnPosition = _muzzle != null ? _muzzle.position : transform.position;
            Vector3 directionToPlayer = player.transform.position - spawnPosition;
            directionToPlayer.y = 0f;

            if (directionToPlayer.sqrMagnitude < 0.0001f)
            {
                directionToPlayer = Vector3.back;
            }

            Quaternion shotRotation = Quaternion.LookRotation(directionToPlayer.normalized, Vector3.up);
            Instantiate(_bulletPrefab, spawnPosition, shotRotation);

            if (_shootClip != null)
            {
                AudioSource.PlayClipAtPoint(_shootClip, spawnPosition, _shootVolume);
            }
        }
    }
}
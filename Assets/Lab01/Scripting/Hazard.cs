using System.Collections.Generic;
using UnityEngine;

namespace Lab01
{
    public abstract class Hazard : MonoBehaviour, IDamageable
    {
        public static readonly List<Hazard> ACTIVE_HAZARDS = new();

        [SerializeField] protected float _MoveSpeed = 4f;
        [SerializeField] protected int _MaxHealth = 2;
        [SerializeField] protected int _ScoreValue = 10;
        [SerializeField] protected float _HitRadius = 0.8f;
        [SerializeField] protected float _DespawnMargin = 3f;
        [SerializeField] protected GameObject _ExplosionPrefab;
        [SerializeField] protected AudioClip _ExplosionClip;
        [SerializeField] protected float _ExplosionVolume = 0.8f;

        protected int _CurrentHealth;
        private bool _isDestroyed;

        public float HitRadius => _HitRadius;
        public bool IsAlive => !_isDestroyed;

        protected virtual void Awake()
        {
            _CurrentHealth = _MaxHealth;
        }

        protected virtual void OnEnable()
        {
            ACTIVE_HAZARDS.Add(this);
        }

        protected virtual void OnDisable()
        {
            ACTIVE_HAZARDS.Remove(this);
        }

        protected virtual void Update()
        {
            Move();
            CheckOutOfBounds();
        }

        protected virtual void Move()
        {
            transform.position += Vector3.back * (_MoveSpeed * Time.deltaTime);
        }

        protected void CheckOutOfBounds()
        {
            if (GameManager.Instance != null && GameManager.Instance.Bounds.IsOutside(transform.position, _DespawnMargin))
            {
                Destroy(gameObject);
            }
        }

        public void TakeDamage(int damage)
        {
            if (_isDestroyed) return;

            _CurrentHealth -= damage;
            if (_CurrentHealth <= 0)
            {
                Explode(true);
            }
        }

        public void Explode(bool isRewardingScore)
        {
            if (_isDestroyed) return;
            _isDestroyed = true;

            if (_ExplosionPrefab != null)
            {
                Instantiate(_ExplosionPrefab, transform.position, Quaternion.identity);
            }

            if (_ExplosionClip != null)
            {
                AudioSource.PlayClipAtPoint(_ExplosionClip, transform.position, _ExplosionVolume);
            }

            if (isRewardingScore && GameManager.Instance != null)
            {
                GameManager.Instance.AddScore(_ScoreValue);
            }

            Destroy(gameObject);
        }
    }
}
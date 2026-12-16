using System.Collections.Generic;
using UnityEngine;

namespace Lab01
{
    public class Bullet : MonoBehaviour
    {
        public static readonly List<Bullet> ACTIVE_BULLETS = new();

        [SerializeField] private float _moveSpeed = 18f;
        [SerializeField] private int _damage = 1;
        [SerializeField] private float _hitRadius = 0.35f;
        [SerializeField] private float _despawnMargin = 2f;
        [SerializeField] private bool _isPlayerBullet = true;

        public int Damage => _damage;
        public float HitRadius => _hitRadius;
        public bool IsPlayerBullet => _isPlayerBullet;

        private void OnEnable()
        {
            ACTIVE_BULLETS.Add(this);
        }

        private void OnDisable()
        {
            ACTIVE_BULLETS.Remove(this);
        }

        private void Update()
        {
            transform.Translate(Vector3.forward * (_moveSpeed * Time.deltaTime), Space.Self);

            if (GameManager.Instance != null && GameManager.Instance.Bounds.IsOutside(transform.position, _despawnMargin))
            {
                Destroy(gameObject);
            }
        }
    }
}
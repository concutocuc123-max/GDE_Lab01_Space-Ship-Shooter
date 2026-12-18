using UnityEngine;

namespace Lab01
{
    public class Asteroid : Hazard
    {
        [SerializeField] private float _minSpinSpeed = 30f;
        [SerializeField] private float _maxSpinSpeed = 120f;

        private Vector3 _spinAxis;
        private float _spinSpeed;

        protected override void Awake()
        {
            base.Awake();
            _spinAxis = Random.onUnitSphere;
            _spinSpeed = Random.Range(_minSpinSpeed, _maxSpinSpeed);
        }

        protected override void Update()
        {
            base.Update();
            transform.Rotate(_spinAxis, _spinSpeed * Time.deltaTime, Space.Self);
        }
    }
}
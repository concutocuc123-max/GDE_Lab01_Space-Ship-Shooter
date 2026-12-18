using System.Collections;
using UnityEngine;

namespace Lab01
{
    public class HazardSpawner : MonoBehaviour
    {
        [SerializeField] private GameObject[] _hazardPrefabs;
        [SerializeField] private float _initialSpawnInterval = 1.6f;
        [SerializeField] private float _minSpawnInterval = 0.45f;
        [SerializeField] private float _intervalDecreaseRate = 0.02f;
        [SerializeField] private float _horizontalPadding = 1f;
        [SerializeField] private float _spawnOffsetZ = 1.5f;

        private Coroutine _spawnRoutine;
        private float _currentInterval;

        private void Start()
        {
            StartSpawning();
        }

        public void StartSpawning()
        {
            StopSpawning();
            _currentInterval = _initialSpawnInterval;
            _spawnRoutine = StartCoroutine(SpawnLoopRoutine());
        }

        public void StopSpawning()
        {
            if (_spawnRoutine != null)
            {
                StopCoroutine(_spawnRoutine);
                _spawnRoutine = null;
            }
        }

        private IEnumerator SpawnLoopRoutine()
        {
            while (GameManager.Instance != null && GameManager.Instance.State == GameState.Playing)
            {
                SpawnHazard();
                yield return new WaitForSeconds(_currentInterval);
                _currentInterval = Mathf.Max(_minSpawnInterval, _currentInterval - _intervalDecreaseRate);
            }
        }

        private void SpawnHazard()
        {
            if (_hazardPrefabs == null || _hazardPrefabs.Length == 0) return;
            if (GameManager.Instance == null) return;

            ScreenBounds bounds = GameManager.Instance.Bounds;
            float randomX = Random.Range(bounds.MinX + _horizontalPadding, bounds.MaxX - _horizontalPadding);
            Vector3 spawnPosition = new Vector3(randomX, 0f, bounds.MaxZ + _spawnOffsetZ);

            int randomIndex = Random.Range(0, _hazardPrefabs.Length);
            GameObject selectedPrefab = _hazardPrefabs[randomIndex];
            if (selectedPrefab != null)
            {
                Instantiate(selectedPrefab, spawnPosition, Quaternion.identity);
            }
        }
    }
}
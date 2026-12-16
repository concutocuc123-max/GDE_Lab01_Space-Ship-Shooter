using System.Collections;
using UnityEngine;

namespace Lab01
{
    public class AutoDestroy : MonoBehaviour
    {
        [SerializeField] private float _lifeTime = 0.6f;
        [SerializeField] private float _shrinkDuration = 0.25f;

        private void Start()
        {
            Invoke(nameof(BeginShrink), _lifeTime);
        }

        private void BeginShrink()
        {
            StartCoroutine(ShrinkRoutine());
        }

        private IEnumerator ShrinkRoutine()
        {
            Vector3 baseScale = transform.localScale;
            for (float elapsed = 0f; elapsed < _shrinkDuration; elapsed += Time.deltaTime)
            {
                float ratio = 1f - (elapsed / _shrinkDuration);
                transform.localScale = baseScale * ratio;
                yield return null;
            }

            Destroy(gameObject);
        }
    }
}
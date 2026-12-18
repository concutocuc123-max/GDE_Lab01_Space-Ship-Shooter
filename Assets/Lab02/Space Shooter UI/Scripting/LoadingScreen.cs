using System.Collections;
using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace Lab02
{
    public class LoadingScreen : MonoBehaviour
    {
        [SerializeField] private Image _progressFill;
        [SerializeField] private TMP_Text _progressTxt;
        [SerializeField] private RectTransform _spinnerIcon;
        [SerializeField] private float _minLoadDuration = 1.5f;

        private void Start()
        {
            StartMotionAnimation();
            StartCoroutine(LoadTargetSceneRoutine());
        }

        private void OnDestroy()
        {
            if (_spinnerIcon != null) _spinnerIcon.DOKill();
        }

        private void StartMotionAnimation()
        {
            if (_spinnerIcon == null) return;

            _spinnerIcon.DORotate(new Vector3(0f, 0f, -360f), 1.2f, RotateMode.FastBeyond360)
                .SetLoops(-1, LoopType.Restart)
                .SetEase(Ease.Linear)
                .SetUpdate(true);
        }

        private IEnumerator LoadTargetSceneRoutine()
        {
            string targetScene = string.IsNullOrEmpty(SceneFlowManager.TARGET_SCENE)
                ? SceneFlowManager.GAME_SCENE
                : SceneFlowManager.TARGET_SCENE;

            AsyncOperation loadOperation = SceneManager.LoadSceneAsync(targetScene);
            if (loadOperation == null) yield break;

            loadOperation.allowSceneActivation = false;
            float elapsed = 0f;

            while (!loadOperation.isDone)
            {
                elapsed += Time.unscaledDeltaTime;
                float asyncProgress = Mathf.Clamp01(loadOperation.progress / 0.9f);
                float timedProgress = _minLoadDuration > 0f ? Mathf.Clamp01(elapsed / _minLoadDuration) : 1f;
                float displayProgress = Mathf.Min(asyncProgress, timedProgress);

                UpdateProgressUI(displayProgress);

                if (asyncProgress >= 1f && timedProgress >= 1f)
                {
                    UpdateProgressUI(1f);
                    yield return new WaitForSecondsRealtime(0.15f);
                    loadOperation.allowSceneActivation = true;
                }

                yield return null;
            }
        }

        private void UpdateProgressUI(float progress)
        {
            if (_progressFill != null)
            {
                _progressFill.fillAmount = progress;
            }

            if (_progressTxt != null)
            {
                _progressTxt.text = $"LOADING... {Mathf.RoundToInt(progress * 100f)}%";
            }
        }
    }
}
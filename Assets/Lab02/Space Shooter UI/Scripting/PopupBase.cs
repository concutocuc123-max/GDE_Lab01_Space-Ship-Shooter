using System;
using DG.Tweening;
using UnityEngine;

namespace Lab02
{
    public abstract class PopupBase : MonoBehaviour
    {
        [SerializeField] protected CanvasGroup _BackdropGroup;
        [SerializeField] protected RectTransform _WindowPanel;
        [SerializeField] protected float _OpenDuration = 0.28f;
        [SerializeField] protected float _CloseDuration = 0.2f;

        protected virtual void OnDestroy()
        {
            KillTweens();
        }

        public virtual void Show()
        {
            gameObject.SetActive(true);
            KillTweens();

            if (_BackdropGroup != null)
            {
                _BackdropGroup.alpha = 0f;
                _BackdropGroup.DOFade(1f, _OpenDuration).SetUpdate(true);
            }

            if (_WindowPanel != null)
            {
                _WindowPanel.localScale = Vector3.one * 0.75f;
                _WindowPanel.DOScale(Vector3.one, _OpenDuration)
                    .SetEase(Ease.OutBack)
                    .SetUpdate(true);
            }
        }

        public virtual void Hide(Action onHidden = null)
        {
            KillTweens();

            if (_BackdropGroup != null)
            {
                _BackdropGroup.DOFade(0f, _CloseDuration).SetUpdate(true);
            }

            if (_WindowPanel != null)
            {
                _WindowPanel.DOScale(Vector3.one * 0.8f, _CloseDuration)
                    .SetEase(Ease.InBack)
                    .SetUpdate(true)
                    .OnComplete(() =>
                    {
                        gameObject.SetActive(false);
                        onHidden?.Invoke();
                    });
            }
            else
            {
                gameObject.SetActive(false);
                onHidden?.Invoke();
            }
        }

        private void KillTweens()
        {
            if (_BackdropGroup != null) _BackdropGroup.DOKill();
            if (_WindowPanel != null) _WindowPanel.DOKill();
        }
    }
}
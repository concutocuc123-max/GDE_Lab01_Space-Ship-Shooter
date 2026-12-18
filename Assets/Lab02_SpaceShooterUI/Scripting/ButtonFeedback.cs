using DG.Tweening;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Lab02
{
    public class ButtonFeedback : MonoBehaviour, IPointerDownHandler, IPointerUpHandler, IPointerClickHandler
    {
        [SerializeField] private float _pressedScale = 0.92f;
        [SerializeField] private float _animDuration = 0.1f;

        private Button _button;
        private Vector3 _defaultScale;

        private void Awake()
        {
            _button = GetComponent<Button>();
            _defaultScale = transform.localScale;
        }

        private void OnDestroy()
        {
            transform.DOKill();
        }

        public void OnPointerDown(PointerEventData eventData)
        {
            if (!CanInteract()) return;

            transform.DOKill();
            transform.DOScale(_defaultScale * _pressedScale, _animDuration)
                .SetEase(Ease.OutQuad)
                .SetUpdate(true);
        }

        public void OnPointerUp(PointerEventData eventData)
        {
            if (!CanInteract()) return;

            transform.DOKill();
            transform.DOScale(_defaultScale, _animDuration)
                .SetEase(Ease.OutBack)
                .SetUpdate(true);
        }

        public void OnPointerClick(PointerEventData eventData)
        {
            if (!CanInteract()) return;

            if (AudioManager.Instance != null)
            {
                AudioManager.Instance.PlayButtonClick();
            }
        }

        private bool CanInteract()
        {
            return _button == null || _button.interactable;
        }
    }
}
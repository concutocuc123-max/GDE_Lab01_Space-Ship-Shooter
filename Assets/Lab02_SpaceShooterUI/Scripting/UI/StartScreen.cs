using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Lab02
{
    public class StartScreen : MonoBehaviour
    {
        [SerializeField] private RectTransform _titleRect;
        [SerializeField] private TMP_Text _highScoreTxt;
        [SerializeField] private Button _playBtn;
        [SerializeField] private Button _settingBtn;
        [SerializeField] private SettingPopup _settingPopup;

        private void Awake()
        {
            if (_playBtn != null) _playBtn.onClick.AddListener(OnPressPlayBtn);
            if (_settingBtn != null) _settingBtn.onClick.AddListener(OnPressSettingBtn);
        }

        private void Start()
        {
            if (_settingPopup != null)
            {
                _settingPopup.gameObject.SetActive(false);
            }

            if (_highScoreTxt != null)
            {
                _highScoreTxt.text = $"BEST SCORE: {SaveManager.GetHighScore()}";
            }

            if (_titleRect != null)
            {
                _titleRect.DOAnchorPosY(_titleRect.anchoredPosition.y + 12f, 1.4f)
                    .SetLoops(-1, LoopType.Yoyo)
                    .SetEase(Ease.InOutSine)
                    .SetUpdate(true);
            }
        }

        private void OnDestroy()
        {
            if (_titleRect != null) _titleRect.DOKill();
            if (_playBtn != null) _playBtn.onClick.RemoveListener(OnPressPlayBtn);
            if (_settingBtn != null) _settingBtn.onClick.RemoveListener(OnPressSettingBtn);
        }

        private void OnPressPlayBtn()
        {
            SceneFlowManager.LoadSceneWithLoading(SceneFlowManager.GAME_SCENE);
        }

        private void OnPressSettingBtn()
        {
            if (_settingPopup != null)
            {
                _settingPopup.Show();
            }
        }
    }
}
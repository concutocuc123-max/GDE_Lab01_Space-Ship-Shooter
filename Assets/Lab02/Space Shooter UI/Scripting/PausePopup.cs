using Lab01;
using UnityEngine;
using UnityEngine.UI;

namespace Lab02
{
    public class PausePopup : PopupBase
    {
        [SerializeField] private Button _resumeBtn;
        [SerializeField] private Button _replayBtn;
        [SerializeField] private Button _homeBtn;

        private void Awake()
        {
            if (_resumeBtn != null) _resumeBtn.onClick.AddListener(OnPressResumeBtn);
            if (_replayBtn != null) _replayBtn.onClick.AddListener(OnPressReplayBtn);
            if (_homeBtn != null) _homeBtn.onClick.AddListener(OnPressHomeBtn);
        }

        protected override void OnDestroy()
        {
            base.OnDestroy();
            if (_resumeBtn != null) _resumeBtn.onClick.RemoveListener(OnPressResumeBtn);
            if (_replayBtn != null) _replayBtn.onClick.RemoveListener(OnPressReplayBtn);
            if (_homeBtn != null) _homeBtn.onClick.RemoveListener(OnPressHomeBtn);
        }

        private void OnPressResumeBtn()
        {
            Hide(() =>
            {
                if (GameManager.Instance != null)
                {
                    GameManager.Instance.SetPaused(false);
                }
            });
        }

        private void OnPressReplayBtn()
        {
            SceneFlowManager.LoadSceneDirect(SceneFlowManager.GAME_SCENE);
        }

        private void OnPressHomeBtn()
        {
            SceneFlowManager.LoadSceneDirect(SceneFlowManager.START_SCENE);
        }
    }
}
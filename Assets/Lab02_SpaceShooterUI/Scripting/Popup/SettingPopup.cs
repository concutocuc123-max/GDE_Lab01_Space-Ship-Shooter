using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Lab02
{
    public class SettingPopup : PopupBase
    {
        [SerializeField] private Button _themeBlueBtn;
        [SerializeField] private Button _themeCrimsonBtn;
        [SerializeField] private Toggle _musicToggle;
        [SerializeField] private TMP_Text _musicStatusTxt;
        [SerializeField] private TMP_Text _themeStatusTxt;
        [SerializeField] private Button _closeBtn;

        private void Awake()
        {
            if (_themeBlueBtn != null) _themeBlueBtn.onClick.AddListener(OnPressThemeBlueBtn);
            if (_themeCrimsonBtn != null) _themeCrimsonBtn.onClick.AddListener(OnPressThemeCrimsonBtn);
            if (_closeBtn != null) _closeBtn.onClick.AddListener(OnPressCloseBtn);
            if (_musicToggle != null) _musicToggle.onValueChanged.AddListener(OnMusicToggleChangedEvent);
        }

        protected override void OnDestroy()
        {
            base.OnDestroy();
            if (_themeBlueBtn != null) _themeBlueBtn.onClick.RemoveListener(OnPressThemeBlueBtn);
            if (_themeCrimsonBtn != null) _themeCrimsonBtn.onClick.RemoveListener(OnPressThemeCrimsonBtn);
            if (_closeBtn != null) _closeBtn.onClick.RemoveListener(OnPressCloseBtn);
            if (_musicToggle != null) _musicToggle.onValueChanged.RemoveListener(OnMusicToggleChangedEvent);
        }

        public override void Show()
        {
            SyncControls();
            base.Show();
        }

        private void SyncControls()
        {
            bool isMusicOn = AudioManager.Instance != null
                ? AudioManager.Instance.IsMusicOn
                : SaveManager.GetIsMusicOn();

            if (_musicToggle != null)
            {
                _musicToggle.SetIsOnWithoutNotify(isMusicOn);
            }

            UpdateMusicLabel(isMusicOn);
            UpdateThemeLabel();
        }

        private void OnPressThemeBlueBtn()
        {
            if (ThemeManager.Instance != null)
            {
                ThemeManager.Instance.SetTheme(0);
                UpdateThemeLabel();
            }
        }

        private void OnPressThemeCrimsonBtn()
        {
            if (ThemeManager.Instance != null)
            {
                ThemeManager.Instance.SetTheme(1);
                UpdateThemeLabel();
            }
        }

        private void OnMusicToggleChangedEvent(bool isMusicOn)
        {
            if (AudioManager.Instance != null)
            {
                AudioManager.Instance.SetMusicOn(isMusicOn);
            }
            UpdateMusicLabel(isMusicOn);
        }

        private void OnPressCloseBtn()
        {
            Hide();
        }

        private void UpdateMusicLabel(bool isMusicOn)
        {
            if (_musicStatusTxt != null)
            {
                _musicStatusTxt.text = isMusicOn ? "Music: ON" : "Music: OFF";
            }
        }

        private void UpdateThemeLabel()
        {
            if (_themeStatusTxt != null && ThemeManager.Instance != null)
            {
                _themeStatusTxt.text = $"Theme: {ThemeManager.Instance.CurrentTheme.ThemeName}";
            }
        }
    }
}
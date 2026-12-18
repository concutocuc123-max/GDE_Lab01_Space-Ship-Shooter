using System;
using UnityEngine;

namespace Lab02
{
    public class ThemeManager : MonoBehaviour
    {
        public static ThemeManager Instance { get; private set; }

        [SerializeField] private ThemePalette[] _themes;

        public event Action<ThemePalette> onThemeChanged;

        public int CurrentThemeIndex { get; private set; }
        public ThemePalette CurrentTheme => _themes[CurrentThemeIndex];

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;
            DontDestroyOnLoad(gameObject);

            EnsureDefaultThemes();
            int savedIndex = SaveManager.GetThemeIndex();
            CurrentThemeIndex = Mathf.Clamp(savedIndex, 0, _themes.Length - 1);
        }

        private void Reset()
        {
            LoadDefaultThemes();
        }

        [ContextMenu("Load Default Themes")]
        private void LoadDefaultThemes()
        {
            _themes = new[]
            {
        new ThemePalette
        {
            ThemeName = "Deep Space",
            BackgroundColor = new Color(0.06f, 0.09f, 0.18f, 1f),
            PanelColor = new Color(0.11f, 0.16f, 0.30f, 0.95f),
            PrimaryButtonColor = new Color(0.16f, 0.56f, 0.96f, 1f),
            SecondaryButtonColor = new Color(0.24f, 0.30f, 0.45f, 1f),
            AccentColor = new Color(0.22f, 0.88f, 0.96f, 1f),
            TextPrimaryColor = Color.white,
            TextSecondaryColor = new Color(0.76f, 0.84f, 0.95f, 1f),
            HealthFillColor = new Color(0.20f, 0.85f, 0.45f, 1f)
        },
        new ThemePalette
        {
            ThemeName = "Crimson Nebula",
            BackgroundColor = new Color(0.16f, 0.05f, 0.10f, 1f),
            PanelColor = new Color(0.27f, 0.10f, 0.17f, 0.95f),
            PrimaryButtonColor = new Color(0.90f, 0.24f, 0.36f, 1f),
            SecondaryButtonColor = new Color(0.42f, 0.22f, 0.30f, 1f),
            AccentColor = new Color(1.00f, 0.72f, 0.24f, 1f),
            TextPrimaryColor = new Color(1.00f, 0.96f, 0.94f, 1f),
            TextSecondaryColor = new Color(0.96f, 0.76f, 0.80f, 1f),
            HealthFillColor = new Color(1.00f, 0.62f, 0.20f, 1f)
        }
    };

#if UNITY_EDITOR
            UnityEditor.EditorUtility.SetDirty(this);
#endif
        }

        private void EnsureDefaultThemes()
        {
            if (_themes != null && _themes.Length >= 2) return;
            LoadDefaultThemes();
        }

        public void SetTheme(int themeIndex)
        {
            if (_themes == null || _themes.Length == 0) return;

            int clampedIndex = Mathf.Clamp(themeIndex, 0, _themes.Length - 1);
            CurrentThemeIndex = clampedIndex;
            SaveManager.SaveThemeIndex(CurrentThemeIndex);
            onThemeChanged?.Invoke(CurrentTheme);
        }
    }
}
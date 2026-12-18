using UnityEngine;
using UnityEngine.UI;

namespace Lab02
{
    [RequireComponent(typeof(Graphic))]
    public class ThemeElement : MonoBehaviour
    {
        [SerializeField] private ThemeColorRole _colorRole = ThemeColorRole.Panel;
        [SerializeField] private bool _isPreservingAlpha;

        private Graphic _graphic;

        private void Awake()
        {
            _graphic = GetComponent<Graphic>();
        }

        private void OnEnable()
        {
            if (ThemeManager.Instance != null)
            {
                ThemeManager.Instance.onThemeChanged += OnThemeChangedEvent;
                ApplyTheme(ThemeManager.Instance.CurrentTheme);
            }
        }

        private void OnDisable()
        {
            if (ThemeManager.Instance != null)
            {
                ThemeManager.Instance.onThemeChanged -= OnThemeChangedEvent;
            }
        }

        private void OnThemeChangedEvent(ThemePalette palette)
        {
            ApplyTheme(palette);
        }

        private void ApplyTheme(ThemePalette palette)
        {
            if (_graphic == null || palette == null) return;

            Color targetColor = palette.GetColor(_colorRole);
            if (_isPreservingAlpha)
            {
                targetColor.a = _graphic.color.a;
            }
            _graphic.color = targetColor;
        }
    }
}
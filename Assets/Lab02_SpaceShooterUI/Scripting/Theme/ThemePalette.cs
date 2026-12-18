using System;
using UnityEngine;

namespace Lab02
{
    [Serializable]
    public class ThemePalette
    {
        public string ThemeName = "Deep Space";
        public Color BackgroundColor = new Color(0.06f, 0.09f, 0.18f, 1f);
        public Color PanelColor = new Color(0.11f, 0.16f, 0.30f, 0.95f);
        public Color PrimaryButtonColor = new Color(0.16f, 0.56f, 0.96f, 1f);
        public Color SecondaryButtonColor = new Color(0.24f, 0.30f, 0.45f, 1f);
        public Color AccentColor = new Color(0.22f, 0.88f, 0.96f, 1f);
        public Color TextPrimaryColor = Color.white;
        public Color TextSecondaryColor = new Color(0.76f, 0.84f, 0.95f, 1f);
        public Color HealthFillColor = new Color(0.20f, 0.85f, 0.45f, 1f);

        public Color GetColor(ThemeColorRole role)
        {
            return role switch
            {
                ThemeColorRole.Background => BackgroundColor,
                ThemeColorRole.Panel => PanelColor,
                ThemeColorRole.PrimaryButton => PrimaryButtonColor,
                ThemeColorRole.SecondaryButton => SecondaryButtonColor,
                ThemeColorRole.Accent => AccentColor,
                ThemeColorRole.TextPrimary => TextPrimaryColor,
                ThemeColorRole.TextSecondary => TextSecondaryColor,
                ThemeColorRole.HealthFill => HealthFillColor,
                _ => Color.white
            };
        }
    }
}
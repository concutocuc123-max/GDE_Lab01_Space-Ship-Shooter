using UnityEngine;

namespace Lab02
{
    public static class SaveManager
    {
        private const string KEY_HIGH_SCORE = "LAB02_HIGH_SCORE";
        private const string KEY_THEME_INDEX = "LAB02_THEME_INDEX";
        private const string KEY_IS_MUSIC_ON = "LAB02_IS_MUSIC_ON";

        public static int GetHighScore()
        {
            return PlayerPrefs.GetInt(KEY_HIGH_SCORE, 0);
        }

        public static bool TrySaveHighScore(int newScore)
        {
            int currentHighScore = GetHighScore();
            if (newScore > currentHighScore)
            {
                PlayerPrefs.SetInt(KEY_HIGH_SCORE, newScore);
                PlayerPrefs.Save();
                return true;
            }
            return false;
        }

        public static int GetThemeIndex()
        {
            return PlayerPrefs.GetInt(KEY_THEME_INDEX, 0);
        }

        public static void SaveThemeIndex(int themeIndex)
        {
            PlayerPrefs.SetInt(KEY_THEME_INDEX, themeIndex);
            PlayerPrefs.Save();
        }

        public static bool GetIsMusicOn()
        {
            return PlayerPrefs.GetInt(KEY_IS_MUSIC_ON, 1) == 1;
        }

        public static void SaveIsMusicOn(bool isMusicOn)
        {
            PlayerPrefs.SetInt(KEY_IS_MUSIC_ON, isMusicOn ? 1 : 0);
            PlayerPrefs.Save();
        }
    }
}
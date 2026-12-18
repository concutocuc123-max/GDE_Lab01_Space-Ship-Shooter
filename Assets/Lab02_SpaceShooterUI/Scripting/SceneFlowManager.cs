using UnityEngine;
using UnityEngine.SceneManagement;

namespace Lab02
{
    public static class SceneFlowManager
    {
        public const string START_SCENE = "Lab02_Start";
        public const string LOADING_SCENE = "Lab02_Loading";
        public const string GAME_SCENE = "Lab02_Game";

        public static string TARGET_SCENE = GAME_SCENE;

        public static void LoadSceneWithLoading(string targetSceneName)
        {
            Time.timeScale = 1f;
            TARGET_SCENE = targetSceneName;
            SceneManager.LoadScene(LOADING_SCENE);
        }

        public static void LoadSceneDirect(string sceneName)
        {
            Time.timeScale = 1f;
            SceneManager.LoadScene(sceneName);
        }
    }
}
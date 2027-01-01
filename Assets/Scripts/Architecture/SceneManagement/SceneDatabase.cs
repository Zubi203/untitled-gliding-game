using UnityEngine;
using System.Collections.Generic;
using UnityEngine.SceneManagement;


public class SceneDatabase
{
    public enum Scenes
    {
        TitleScreen,
        MainLevel,
        UIOverlay,
        LevelEnd
    }

    static Dictionary<Scenes, string> scenePaths = new Dictionary<Scenes, string>
    {
        {Scenes.TitleScreen , "TitleScreen"},
        {Scenes.MainLevel , "MainLevel"},
        {Scenes.UIOverlay , "UIOverlay"},
        {Scenes.LevelEnd , "LevelEndScene"}
    };

    public static string GetSceneName(Scenes targetScene)
    {
        return scenePaths[targetScene];
    }

    public static int GetSceneBuildIndex(Scenes targetScene)
    {
        return SceneUtility.GetBuildIndexByScenePath(scenePaths[targetScene]);
    }
}

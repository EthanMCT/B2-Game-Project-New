using System.Collections.Generic;

public static class LevelManager
{
    public static List<string> Levels = new List<string>
    {
        "Escape 1",
        "Escape 2",
        "Sandbox 1",
        "Sandbox 2",
        "Sky 1"
    };

    public static string GetNextLevel(string currentLevel)
    {
        int i = Levels.IndexOf(currentLevel);
        return (i >= 0 && i < Levels.Count - 1) ? Levels[i + 1] : null;
    }
}


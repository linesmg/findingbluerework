using UnityEditor;
using System.IO;
using System.Linq;

public class ForceBuild
{
    [MenuItem("Tools/Force Build Android")]
    public static void BuildAPK()
    {
        Directory.CreateDirectory("C:/Build");

        string[] scenes = EditorBuildSettings.scenes
            .Where(s => s.enabled)
            .Select(s => s.path)
            .ToArray();

        BuildPipeline.BuildPlayer(
            scenes,
            "C:/Build/FindingBlueRework.apk",
            BuildTarget.Android,
            BuildOptions.None
        );
    }
}

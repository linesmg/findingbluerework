using System.IO;
using System.Text;
using UnityEditor;
using UnityEngine;
using UnityEngine.SceneManagement;

public class DumpSceneToTxt
{
    [MenuItem("Tools/Dump Active Scene to TXT")]
    public static void DumpScene()
    {
        Scene scene = SceneManager.GetActiveScene();
        StringBuilder sb = new StringBuilder();
        sb.AppendLine($"Scene: {scene.name} ({scene.path})");
        sb.AppendLine("==========================================");

        foreach (GameObject root in scene.GetRootGameObjects())
        {
            DumpTransform(root.transform, 0, sb);
        }

        string outPath = Path.Combine(Directory.GetParent(Application.dataPath).FullName, "SceneDump.txt");
        File.WriteAllText(outPath, sb.ToString(), Encoding.UTF8);
        Debug.Log($"[DumpSceneToTxt] Сцена выгружена в: {outPath}");
        EditorUtility.RevealInFinder(outPath);
    }

    private static void DumpTransform(Transform t, int depth, StringBuilder sb)
    {
        string indent = new string(' ', depth * 2);
        string active = t.gameObject.activeSelf ? "" : " [INACTIVE]";
        string layer = LayerMask.LayerToName(t.gameObject.layer);
        Vector3 p = t.position;
        Vector3 r = t.eulerAngles;
        Vector3 s = t.lossyScale;

        sb.AppendLine($"{indent}- {t.name}{active} | Tag: {t.tag} | Layer: {layer} | WorldPos: ({p.x:F2}, {p.y:F2}, {p.z:F2}) | Rot: ({r.x:F1}, {r.y:F1}, {r.z:F1}) | WorldScale: ({s.x:F2}, {s.y:F2}, {s.z:F2})");

        for (int i = 0; i < t.childCount; i++)
        {
            DumpTransform(t.GetChild(i), depth + 1, sb);
        }
    }
}

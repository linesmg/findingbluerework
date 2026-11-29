using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

public class CleanLegacyScenes
{
    [MenuItem("Tools/Fix Legacy GUILayer in All Build Scenes")]
    static void FixAllScenes()
    {
        foreach (var scene in EditorBuildSettings.scenes)
        {
            if (!scene.enabled) continue;
            var openedScene = EditorSceneManager.OpenScene(scene.path);

            foreach (GameObject go in Resources.FindObjectsOfTypeAll<GameObject>())
            {
                if (go.scene == openedScene)
                {
                    GameObjectUtility.RemoveMonoBehavioursWithMissingScript(go);
                    EditorUtility.SetDirty(go);
                }
            }

            EditorSceneManager.MarkSceneDirty(openedScene);
            EditorSceneManager.SaveScene(openedScene);
        }
        Debug.Log("Все сломанные компоненты GUILayer удалены, сцены сохранены!");
    }
}

using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

public class ApplyCombatHudToAllLevels
{
    [MenuItem("Tools/Apply CombatHUD to All Levels")]
    public static void ApplyToAll()
    {
        GameObject hudPrefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/CombatCanvas.prefab");
        if (hudPrefab == null)
        {
            EditorUtility.DisplayDialog("Ошибка", "Не найден префаб Assets/Prefabs/CombatCanvas.prefab!", "ОК");
            return;
        }

        Material defaultSkybox = AssetDatabase.GetBuiltinExtraResource<Material>("Default-Skybox.mat");
        string[] oldObjectsToDisable = { "Radar", "03EZ GUI Container", "UICamera", "10 Rotate Player Btn", "03LoadingObject" };
        string[] sceneGuids = AssetDatabase.FindAssets("t:Scene", new[] { "Assets" });
        int updatedCount = 0;

        foreach (string guid in sceneGuids)
        {
            string path = AssetDatabase.GUIDToAssetPath(guid);
            string sceneName = System.IO.Path.GetFileNameWithoutExtension(path);
            if (!sceneName.StartsWith("s") || sceneName.Length < 3 || !char.IsDigit(sceneName[1]))
                continue;

            Scene scene = EditorSceneManager.OpenScene(path, OpenSceneMode.Single);

            foreach (GameObject root in scene.GetRootGameObjects())
            {
                foreach (string oldName in oldObjectsToDisable)
                {
                    if (root.name == oldName && root.activeSelf)
                        root.SetActive(false);
                }
            }

            if (GameObject.Find("CombatCanvas") == null)
            {
                GameObject instance = (GameObject)PrefabUtility.InstantiatePrefab(hudPrefab);
                instance.name = "CombatCanvas";
            }

            if (Object.FindObjectOfType<UnityEngine.EventSystems.EventSystem>() == null)
            {
                GameObject es = new GameObject("EventSystem");
                es.AddComponent<UnityEngine.EventSystems.EventSystem>();
                es.AddComponent<UnityEngine.EventSystems.StandaloneInputModule>();
            }

            if (RenderSettings.skybox == null)
                RenderSettings.skybox = defaultSkybox;

            Camera cam = Camera.main;
            if (cam == null)
            {
                foreach (GameObject root in scene.GetRootGameObjects())
                {
                    Camera[] cams = root.GetComponentsInChildren<Camera>(true);
                    foreach (Camera c in cams)
                    {
                        if (c != null && c.CompareTag("MainCamera"))
                        {
                            cam = c;
                            break;
                        }
                    }
                    if (cam != null) break;
                }
            }
            if (cam != null)
            {
                cam.clearFlags = CameraClearFlags.Skybox;
                EditorUtility.SetDirty(cam);
            }

            // MeshCollider -> convex для некинематических Rigidbody
            foreach (MeshCollider mc in Object.FindObjectsOfType<MeshCollider>(true))
            {
                Rigidbody rb = mc.GetComponent<Rigidbody>();
                if (rb != null && !rb.isKinematic && !mc.convex)
                {
                    mc.convex = true;
                }
            }

            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene);
            updatedCount++;
        }

        EditorUtility.DisplayDialog("Готово!", $"Современный HUD, небо и convex-коллайдеры применены к {updatedCount} уровням!", "Отлично");
    }
}
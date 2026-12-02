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

        string[] oldObjectsToDisable = { "Radar", "03EZ GUI Container", "UICamera", "10 Rotate Player Btn", "03LoadingObject" };
        string[] sceneGuids = AssetDatabase.FindAssets("t:Scene", new[] { "Assets" });
        int updatedCount = 0;

        foreach (string guid in sceneGuids)
        {
            string path = AssetDatabase.GUIDToAssetPath(guid);
            string sceneName = System.IO.Path.GetFileNameWithoutExtension(path);

            // Обрабатываем только боевые сцены s11..s116 (пропускаем главное меню и прочие сцены)
            if (!sceneName.StartsWith("s") || sceneName.Length < 3 || !char.IsDigit(sceneName[1]))
                continue;

            Scene scene = EditorSceneManager.OpenScene(path, OpenSceneMode.Single);

            // 1. Выключаем старый EZGUI и радар
            foreach (GameObject root in scene.GetRootGameObjects())
            {
                foreach (string oldName in oldObjectsToDisable)
                {
                    if (root.name == oldName && root.activeSelf)
                        root.SetActive(false);
                }
            }

            // 2. Если нового CombatCanvas ещё нет — добавляем префаб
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


            EditorSceneManager.SaveScene(scene);
            updatedCount++;
        }

                    if (Object.FindObjectOfType<UnityEngine.EventSystems.EventSystem>() == null)
            {
                GameObject es = new GameObject("EventSystem");
                es.AddComponent<UnityEngine.EventSystems.EventSystem>();
                es.AddComponent<UnityEngine.EventSystems.StandaloneInputModule>();
            }


        EditorUtility.DisplayDialog("Готово!", $"Современный HUD применён к {updatedCount} уровням!", "Отлично");
    }
}

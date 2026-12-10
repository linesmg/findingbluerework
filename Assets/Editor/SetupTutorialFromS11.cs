using System;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;

public static class SetupTutorialFromS11
{
    [MenuItem("Tools/Copy Combat HUD to Tutorial Scene")]
    public static void CopyToTutorial()
    {
        if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;

        string originalScenePath = SceneManager.GetActiveScene().path;
        string s11Path = "Assets/01Scene/StageScene/01Stages/s11.unity";
        string tutorialPath = "Assets/01Scene/StageScene/01Stages/instruction.unity";
        if (string.IsNullOrEmpty(tutorialPath)) tutorialPath = FindScenePath("tutorial");
        if (string.IsNullOrEmpty(tutorialPath)) tutorialPath = FindScenePath("s01");

        if (string.IsNullOrEmpty(s11Path) || string.IsNullOrEmpty(tutorialPath))
        {
            Debug.LogError($"[SetupTutorial] Не найдена сцена: s11='{s11Path}', tutorial='{tutorialPath}'. Открой сцену туториала и укажи точное имя.");
            return;
        }

        string tempPrefabPath = "Assets/TempCombatCanvasForTutorial.prefab";
        try
        {
            // 1. Открываем s11 и сохраняем CombatCanvas во временный префаб со всеми привязками
            Scene s11 = EditorSceneManager.OpenScene(s11Path, OpenSceneMode.Single);
            GameObject combatCanvas = GameObject.Find("CombatCanvas");
            if (combatCanvas == null)
            {
                Debug.LogError("[SetupTutorial] В сцене s11 не найден объект CombatCanvas!");
                return;
            }
            PrefabUtility.SaveAsPrefabAsset(combatCanvas, tempPrefabPath);

            // 2. Открываем сцену туториала и применяем все настройки
            Scene tutScene = EditorSceneManager.OpenScene(tutorialPath, OpenSceneMode.Single);

            GameObject oldCanvas = GameObject.Find("CombatCanvas");
            if (oldCanvas != null) UnityEngine.Object.DestroyImmediate(oldCanvas);

            GameObject prefab = AssetDatabase.LoadAssetAtPath<GameObject>(tempPrefabPath);
            GameObject instance = (GameObject)PrefabUtility.InstantiatePrefab(prefab, tutScene);
            instance.name = "CombatCanvas";
            PrefabUtility.UnpackPrefabInstance(instance, PrefabUnpackMode.Completely, InteractionMode.AutomatedAction);

            // 3. Добавляем EventSystem, если его нет
            if (UnityEngine.Object.FindObjectOfType<EventSystem>() == null)
            {
                new GameObject("EventSystem", typeof(EventSystem), typeof(StandaloneInputModule));
            }

            // 4. Выключаем старый EZGUI-контейнер (не удаляя, чтобы не бить ссылки)
            foreach (GameObject go in UnityEngine.Object.FindObjectsOfType<GameObject>(true))
            {
                string n = go.name.ToLowerInvariant();
                if (n.Contains("ez gui") || n.Contains("ezgui") || n == "03ez gui container")
                {
                    go.SetActive(false);
                }
            }

            // 5. Настраиваем MouseLook на Main Camera (как на s11/s12)
            GameObject playerObj = GameObject.Find("Player");
            GameObject mainCamObj = GameObject.Find("Main Camera");
            if (mainCamObj != null)
            {
                MouseLook ml = mainCamObj.GetComponent<MouseLook>();
                if (ml == null && playerObj != null) ml = playerObj.GetComponentInChildren<MouseLook>(true);
                if (ml != null)
                {
                    ml.cameraTransform = mainCamObj.transform;
                    if (playerObj != null) ml.playerBody = playerObj.transform;
                    ml.baseSensitivity = 2f;
                    EditorUtility.SetDirty(ml);
                }
            }

            EditorSceneManager.MarkSceneDirty(tutScene);
            EditorSceneManager.SaveScene(tutScene);
            Debug.Log($"[SetupTutorial] Готово! CombatCanvas и настройки камеры перенесены в '{tutorialPath}'.");
        }
        finally
        {
            if (AssetDatabase.LoadAssetAtPath<GameObject>(tempPrefabPath) != null)
                AssetDatabase.DeleteAsset(tempPrefabPath);
            if (!string.IsNullOrEmpty(originalScenePath))
                EditorSceneManager.OpenScene(originalScenePath, OpenSceneMode.Single);
        }
    }

    private static string FindScenePath(string sceneName)
    {
        string[] guids = AssetDatabase.FindAssets($"{sceneName} t:Scene", new[] { "Assets" });
        foreach (string guid in guids)
        {
            string p = AssetDatabase.GUIDToAssetPath(guid);
            if (System.IO.Path.GetFileNameWithoutExtension(p).Equals(sceneName, StringComparison.OrdinalIgnoreCase))
                return p;
        }
        return null;
    }
}

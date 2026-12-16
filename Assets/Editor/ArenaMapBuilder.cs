using UnityEditor;
using UnityEngine;

public class ArenaMapBuilder
{
    private static Material matNeutral;
    private static Material matBlue;
    private static Material matRed;
    private static Material matGold;

    [MenuItem("Tools/Build Tactical Arena")]
    public static void BuildArena()
    {
        GameObject oldArena = GameObject.Find("TacticalArena_Root");
        if (oldArena != null)
        {
            Undo.DestroyObjectImmediate(oldArena);
        }

        InitMaterials();

        Vector3 arenaCenter = Vector3.zero;
        float floorTopY = 0f;
        float halfSizeX = 20f;
        float halfSizeZ = 20f;

        GameObject blueSpawn = GameObject.Find("BlueSpawn");
        GameObject redSpawn = GameObject.Find("RedSpawn");

        if (blueSpawn != null && redSpawn != null)
        {
            arenaCenter = (blueSpawn.transform.position + redSpawn.transform.position) * 0.5f;
        }

        if (Physics.Raycast(arenaCenter + Vector3.up * 20f, Vector3.down, out RaycastHit hit, 50f))
        {
            floorTopY = hit.point.y;
            Bounds b = hit.collider.bounds;
            arenaCenter.x = b.center.x;
            arenaCenter.z = b.center.z;
            halfSizeX = Mathf.Clamp(b.extents.x * 0.85f, 12f, 35f);
            halfSizeZ = Mathf.Clamp(b.extents.z * 0.85f, 12f, 35f);
        }

        Vector3 origin = new Vector3(arenaCenter.x, floorTopY + 0.002f, arenaCenter.z);

        GameObject root = new GameObject("TacticalArena_Root");
        root.transform.position = origin;
        Undo.RegisterCreatedObjectUndo(root, "Build Tactical Arena");

        float scaleX = halfSizeX / 20f;
        float scaleZ = halfSizeZ / 20f;

        // 1. ЦЕНТР КАРТЫ (МИД) — Мост, опоры и рампы с плавным заходом
        GameObject midGroup = CreateGroup("01_Mid_Bridge", root.transform);
        float bridgeW = 7f * scaleX;
        float bridgeD = 7f * scaleZ;
        CreateBox("Mid_Bridge_Floor", new Vector3(0f, 2.2f, 0f), new Vector3(bridgeW, 0.4f, bridgeD), matGold, midGroup.transform);

        float px = bridgeW * 0.5f - 0.65f;
        float pz = bridgeD * 0.5f - 0.65f;
        CreateBox("Mid_Pillar_NW", new Vector3(-px, 1.0f, pz), new Vector3(1.1f, 2.0f, 1.1f), matNeutral, midGroup.transform);
        CreateBox("Mid_Pillar_NE", new Vector3(px, 1.0f, pz), new Vector3(1.1f, 2.0f, 1.1f), matNeutral, midGroup.transform);
        CreateBox("Mid_Pillar_SW", new Vector3(-px, 1.0f, -pz), new Vector3(1.1f, 2.0f, 1.1f), matNeutral, midGroup.transform);
        CreateBox("Mid_Pillar_SE", new Vector3(px, 1.0f, -pz), new Vector3(1.1f, 2.0f, 1.1f), matNeutral, midGroup.transform);

        CreateBox("Mid_TopCover_BlueSide", new Vector3(0f, 2.85f, -bridgeD * 0.5f + 0.25f), new Vector3(bridgeW * 0.65f, 0.9f, 0.4f), matBlue, midGroup.transform);
        CreateBox("Mid_TopCover_RedSide", new Vector3(0f, 2.85f, bridgeD * 0.5f - 0.25f), new Vector3(bridgeW * 0.65f, 0.9f, 0.4f), matRed, midGroup.transform);

        float rampX = bridgeW * 0.5f + 2.25f;
        CreateRamp("Mid_Ramp_West", new Vector3(-rampX, 0.98f, 0f), new Vector3(5.4f, 0.3f, 2.8f), new Vector3(0f, 0f, 23f), matGold, midGroup.transform);
        CreateRamp("Mid_Ramp_East", new Vector3(rampX, 0.98f, 0f), new Vector3(5.4f, 0.3f, 2.8f), new Vector3(0f, 0f, -23f), matGold, midGroup.transform);

        // 2. ЗАПАДНЫЙ ФЛАНГ (Ближний бой)
        GameObject westGroup = CreateGroup("02_West_CloseCombat", root.transform);
        CreateBox("West_Container_Center", new Vector3(-14f * scaleX, 1.5f, 0f), new Vector3(3.2f, 3.0f, 6.5f * scaleZ), matGold, westGroup.transform);
        CreateBox("West_Container_Blue", new Vector3(-11f * scaleX, 1.4f, -8.5f * scaleZ), new Vector3(4.5f * scaleX, 2.8f, 2.5f), matBlue, westGroup.transform);
        CreateBox("West_Container_Red", new Vector3(-11f * scaleX, 1.4f, 8.5f * scaleZ), new Vector3(4.5f * scaleX, 2.8f, 2.5f), matRed, westGroup.transform);
        CreateBox("West_SideWall_Blue", new Vector3(-17.5f * scaleX, 1.3f, -5.5f * scaleZ), new Vector3(2.2f, 2.6f, 2.2f), matNeutral, westGroup.transform);
        CreateBox("West_SideWall_Red", new Vector3(-17.5f * scaleX, 1.3f, 5.5f * scaleZ), new Vector3(2.2f, 2.6f, 2.2f), matNeutral, westGroup.transform);

        // 3. ВОСТОЧНЫЙ ФЛАНГ (Дальние перестрелки / CROUCH и JUMP)
        GameObject eastGroup = CreateGroup("03_East_LongRange", root.transform);
        CreateBox("East_CrateLow_Center", new Vector3(12.6f * scaleX, 0.55f, 0f), new Vector3(2.4f, 1.1f, 2.78f), matNeutral, eastGroup.transform);
        CreateBox("East_CrateHigh_Center", new Vector3(15.05f * scaleX, 1.1f, 0f), new Vector3(2.4f, 2.2f, 2.82f), matGold, eastGroup.transform);

        CreateBox("East_CrouchWall_Blue1", new Vector3(11.5f * scaleX, 0.525f, -7.5f * scaleZ), new Vector3(3.5f * scaleX, 1.05f, 0.6f), matBlue, eastGroup.transform);
        CreateBox("East_CrouchWall_Blue2", new Vector3(16.5f * scaleX, 0.525f, -10.5f * scaleZ), new Vector3(3.0f * scaleX, 1.05f, 0.6f), matNeutral, eastGroup.transform);
        CreateBox("East_CrouchWall_Red1", new Vector3(11.5f * scaleX, 0.525f, 7.5f * scaleZ), new Vector3(3.5f * scaleX, 1.05f, 0.6f), matRed, eastGroup.transform);
        CreateBox("East_CrouchWall_Red2", new Vector3(16.5f * scaleX, 0.525f, 10.5f * scaleZ), new Vector3(3.0f * scaleX, 1.05f, 0.6f), matNeutral, eastGroup.transform);

        // 4. БАЗА СИНИХ (плотное прикрытие от прострелов с моста)
        GameObject blueBase = CreateGroup("04_Blue_SpawnCover", root.transform);
        CreateBox("Blue_SpawnWall_Left", new Vector3(-4.2f * scaleX, 1.4f, -15.5f * scaleZ), new Vector3(4.8f * scaleX, 2.8f, 0.8f), matBlue, blueBase.transform);
        CreateBox("Blue_SpawnWall_Right", new Vector3(4.2f * scaleX, 1.4f, -15.5f * scaleZ), new Vector3(4.8f * scaleX, 2.8f, 0.8f), matBlue, blueBase.transform);
        CreateBox("Blue_CenterBunker", new Vector3(0f, 0.8f, -12.5f * scaleZ), new Vector3(5.6f * scaleX, 1.6f, 0.8f), matBlue, blueBase.transform);

        // 5. БАЗА КРАСНЫХ (плотное прикрытие от прострелов с моста)
        GameObject redBase = CreateGroup("05_Red_SpawnCover", root.transform);
        CreateBox("Red_SpawnWall_Left", new Vector3(-4.2f * scaleX, 1.4f, 15.5f * scaleZ), new Vector3(4.8f * scaleX, 2.8f, 0.8f), matRed, redBase.transform);
        CreateBox("Red_SpawnWall_Right", new Vector3(4.2f * scaleX, 1.4f, 15.5f * scaleZ), new Vector3(4.8f * scaleX, 2.8f, 0.8f), matRed, redBase.transform);
        CreateBox("Red_CenterBunker", new Vector3(0f, 0.8f, 12.5f * scaleZ), new Vector3(5.6f * scaleX, 1.6f, 0.8f), matRed, redBase.transform);

        // 6. ПОДЪЁМ ВНЕШНИХ СТЕН АРЕНЫ
        GameObject[] allObjects = Object.FindObjectsOfType<GameObject>();
        foreach (GameObject obj in allObjects)
        {
            if (obj.name.StartsWith("lmtWall"))
            {
                Vector3 s = obj.transform.localScale;
                if (s.y < 8f)
                {
                    Undo.RecordObject(obj.transform, "Raise Outer Wall");
                    float newHeight = 8f;
                    obj.transform.localScale = new Vector3(s.x, newHeight, s.z);
                    obj.transform.position = new Vector3(obj.transform.position.x, floorTopY + newHeight * 0.5f, obj.transform.position.z);
                }
            }
        }

        // 7. СПАВНЫ (строго на Y = 4 за защитными стенами)
        if (blueSpawn != null)
        {
            Undo.RecordObject(blueSpawn.transform, "Move BlueSpawn");
            blueSpawn.transform.position = new Vector3(origin.x - 4.5f * scaleX, 4f, origin.z - 18.0f * scaleZ);
            blueSpawn.transform.rotation = Quaternion.Euler(0f, 0f, 0f);
        }

        if (redSpawn != null)
        {
            Undo.RecordObject(redSpawn.transform, "Move RedSpawn");
            redSpawn.transform.position = new Vector3(origin.x + 4.5f * scaleX, 4f, origin.z + 18.0f * scaleZ);
            redSpawn.transform.rotation = Quaternion.Euler(0f, 180f, 0f);
        }

        // 8. РАЗМЕЩЕНИЕ ИНФО-ДОСОК (MyBoard) НА ВНЕШНИХ СТЕНАХ У СПАВНОВ
        GameObject myBoard = GameObject.Find("MyBoard");
        GameObject oldRedBoard = GameObject.Find("MyBoard_RedSide");
        if (oldRedBoard != null) Undo.DestroyObjectImmediate(oldRedBoard);

        if (myBoard != null)
        {
            Undo.RecordObject(myBoard.transform, "Place Blue Board");
            myBoard.transform.position = new Vector3(origin.x, floorTopY + 3.2f, origin.z - halfSizeZ - 2.5f);
            myBoard.transform.rotation = Quaternion.Euler(0f, 0f, 0f);

            GameObject redBoard = Object.Instantiate(myBoard, myBoard.transform.parent);
            redBoard.name = "MyBoard_RedSide";
            redBoard.transform.position = new Vector3(origin.x, floorTopY + 3.2f, origin.z + halfSizeZ + 2.5f);
            redBoard.transform.rotation = Quaternion.Euler(0f, 180f, 0f);
            Undo.RegisterCreatedObjectUndo(redBoard, "Create Red Board");
        }

        AssetDatabase.SaveAssets();
        Selection.activeGameObject = root;
        Debug.Log($"Tactical Arena finalized at {origin}: spawns at Y=4, boards placed on both sides!");
    }

    private static GameObject CreateGroup(string name, Transform parent)
    {
        GameObject go = new GameObject(name);
        go.transform.SetParent(parent, false);
        return go;
    }

    private static void CreateBox(string name, Vector3 pos, Vector3 scale, Material mat, Transform parent)
    {
        GameObject box = GameObject.CreatePrimitive(PrimitiveType.Cube);
        box.name = name;
        box.transform.SetParent(parent, false);
        box.transform.localPosition = pos;
        box.transform.localScale = scale;
        box.isStatic = true;
        if (mat != null) box.GetComponent<Renderer>().sharedMaterial = mat;
    }

        private static void CreateRamp(string name, Vector3 pos, Vector3 scale, Vector3 eulerRot, Material mat, Transform parent)
    {
        GameObject ramp = GameObject.CreatePrimitive(PrimitiveType.Cube);
        ramp.name = name;
        ramp.transform.SetParent(parent, false);
        ramp.transform.localPosition = pos;
        ramp.transform.localScale = scale;
        ramp.transform.localEulerAngles = eulerRot;
        ramp.isStatic = true;
        if (mat != null)
        {
            Renderer r = ramp.GetComponent(typeof(Renderer)) as Renderer;
            if (r != null) r.sharedMaterial = mat;
        }
    }

    private static void InitMaterials()
    {
        string folder = "Assets/Materials/Arena";
        if (!AssetDatabase.IsValidFolder("Assets/Materials")) AssetDatabase.CreateFolder("Assets", "Materials");
        if (!AssetDatabase.IsValidFolder(folder)) AssetDatabase.CreateFolder("Assets/Materials", "Arena");

        matNeutral = GetOrCreateMat($"{folder}/Arena_Neutral.mat", new Color(0.28f, 0.30f, 0.34f));
        matBlue = GetOrCreateMat($"{folder}/Arena_Blue.mat", new Color(0.15f, 0.42f, 0.88f));
        matRed = GetOrCreateMat($"{folder}/Arena_Red.mat", new Color(0.85f, 0.22f, 0.22f));
        matGold = GetOrCreateMat($"{folder}/Arena_Gold.mat", new Color(0.85f, 0.65f, 0.18f));
    }

    private static Material GetOrCreateMat(string path, Color color)
    {
        Material mat = AssetDatabase.LoadAssetAtPath(path, typeof(Material)) as Material;
        if (mat == null)
        {
            Shader shader = Shader.Find("Universal Render Pipeline/Lit");
            if (shader == null) shader = Shader.Find("Standard");
            mat = new Material(shader) { color = color };
            AssetDatabase.CreateAsset(mat, path);
        }
        return mat;
    }
}

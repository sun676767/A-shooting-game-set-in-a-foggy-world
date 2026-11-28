using UnityEngine;
using UnityEditor;

public class BuildingGenerator : EditorWindow
{
    private Vector3 moveOffset = new Vector3(1f, 0f, 0f);
    private Vector3 targetPosition = Vector3.zero;

    // 1. 에디터 전용 컨트롤 패널 열기
    [MenuItem("Tools/Building Controller (생성 및 일괄 이동)")]
    public static void ShowWindow()
    {
        GetWindow<BuildingGenerator>("Building Tool");
    }

    // 2. 단축키로 최상위 건물 바로 선택 (Ctrl + Alt + B)
    [MenuItem("Tools/Select Whole Building %&b")]
    public static void SelectRootBuilding()
    {
        GameObject root = GameObject.Find("Apartment_5Story");
        if (root != null)
        {
            Selection.activeGameObject = root;
            if (SceneView.lastActiveSceneView != null)
                SceneView.lastActiveSceneView.FrameSelected();
        }
        else
        {
            Debug.LogWarning("씬에 'Apartment_5Story' 건물이 없습니다. 먼저 건물을 생성하세요.");
        }
    }

    private void OnGUI()
    {
        GUILayout.Label("1. 건물 생성", EditorStyles.boldLabel);
        if (GUILayout.Button("5층 건물 새로 생성 (Generate)", GUILayout.Height(30)))
        {
            Build();
        }

        EditorGUILayout.Space(10);
        GUILayout.Label("2. 건물 전체 일괄 이동", EditorStyles.boldLabel);

        GameObject root = GameObject.Find("Apartment_5Story");
        if (root == null)
        {
            EditorGUILayout.HelpBox("건물이 존재하지 않습니다. 위 버튼을 눌러 먼저 생성하세요.", MessageType.Info);
            return;
        }

        // 버튼 클릭 시 최상위 부모를 강제 선택하여 기즈모(화살표)로 이동 가능하게 함
        if (GUILayout.Button("건물 전체 선택 (씬 뷰 화살표로 이동)", GUILayout.Height(28)))
        {
            Selection.activeGameObject = root;
            Tools.current = Tool.Move; // 이동 툴(W) 자동 활성화
        }

        EditorGUILayout.Space(8);
        GUILayout.Label("좌표 직접 지정 (Absolute Position)");
        targetPosition = EditorGUILayout.Vector3Field("목표 위치", root.transform.position);
        if (targetPosition != root.transform.position)
        {
            Undo.RecordObject(root.transform, "Move Whole Building");
            root.transform.position = targetPosition;
        }

        EditorGUILayout.Space(8);
        GUILayout.Label("상대 거리만큼 일괄 이동 (Offset)");
        moveOffset = EditorGUILayout.Vector3Field("이동량 (X, Y, Z)", moveOffset);
        if (GUILayout.Button("입력한 이동량만큼 옮기기"))
        {
            MoveBuilding(root.transform, moveOffset);
        }

        // 방향별 빠른 이동 버튼
        EditorGUILayout.BeginHorizontal();
        if (GUILayout.Button("◀ X -1")) MoveBuilding(root.transform, Vector3.left);
        if (GUILayout.Button("X +1 ▶")) MoveBuilding(root.transform, Vector3.right);
        if (GUILayout.Button("▲ Z +1")) MoveBuilding(root.transform, Vector3.forward);
        if (GUILayout.Button("▼ Z -1")) MoveBuilding(root.transform, Vector3.back);
        EditorGUILayout.EndHorizontal();
    }

    private void MoveBuilding(Transform rootTransform, Vector3 delta)
    {
        Undo.RecordObject(rootTransform, "Move Building Offset");
        rootTransform.position += delta;
        Selection.activeGameObject = rootTransform.gameObject;
    }

    public static void Build()
    {
        GameObject existing = GameObject.Find("Apartment_5Story");
        if (existing != null) DestroyImmediate(existing);

        GameObject root = new GameObject("Apartment_5Story");
        Undo.RegisterCreatedObjectUndo(root, "Create 5-Story Building");

        // 자식 오브젝트를 클릭해도 부모가 우선 선택되도록 SelectionBase 속성 부여
        root.AddComponent<BuildingRootMarker>();

        Shader shader = Shader.Find("Universal Render Pipeline/Lit");
        if (shader == null) shader = Shader.Find("Standard");

        Material wallMat = CreateMat(shader, new Color(0.85f, 0.83f, 0.78f));
        Material roofMat = CreateMat(shader, new Color(0.35f, 0.22f, 0.18f));
        Material glassMat = CreateMat(shader, new Color(0.2f, 0.45f, 0.65f));
        Material frameMat = CreateMat(shader, new Color(0.25f, 0.25f, 0.28f));
        Material potMat = CreateMat(shader, new Color(0.72f, 0.35f, 0.22f));
        Material plantMat = CreateMat(shader, new Color(0.18f, 0.55f, 0.22f));

        int floors = 5;
        int windowsPerFloor = 3;
        float floorHeight = 3.0f;
        float buildingWidth = 12.0f;
        float buildingDepth = 8.0f;

        float totalHeight = floors * floorHeight;
        CreatePrimitive(PrimitiveType.Cube, "Building_Body", root.transform,
            new Vector3(0, totalHeight / 2f, 0),
            new Vector3(buildingWidth, totalHeight, buildingDepth), wallMat);

        GameObject roofGroup = new GameObject("Roof_Group");
        roofGroup.transform.SetParent(root.transform);
        roofGroup.transform.localPosition = new Vector3(0, totalHeight, 0);

        CreatePrimitive(PrimitiveType.Cube, "Roof_Base", roofGroup.transform,
            new Vector3(0, 0.2f, 0),
            new Vector3(buildingWidth + 0.8f, 0.4f, buildingDepth + 0.8f), roofMat);

        float slopeAngle = 25f;
        float roofSlopeWidth = (buildingDepth / 2f + 0.6f) / Mathf.Cos(slopeAngle * Mathf.Deg2Rad);

        GameObject roofFront = CreatePrimitive(PrimitiveType.Cube, "Roof_Slope_Front", roofGroup.transform,
            new Vector3(0, 1.25f, -buildingDepth / 4f),
            new Vector3(buildingWidth + 0.8f, 0.3f, roofSlopeWidth), roofMat);
        roofFront.transform.localRotation = Quaternion.Euler(slopeAngle, 0, 0);

        GameObject roofBack = CreatePrimitive(PrimitiveType.Cube, "Roof_Slope_Back", roofGroup.transform,
            new Vector3(0, 1.25f, buildingDepth / 4f),
            new Vector3(buildingWidth + 0.8f, 0.3f, roofSlopeWidth), roofMat);
        roofBack.transform.localRotation = Quaternion.Euler(-slopeAngle, 0, 0);

        float frontZ = -buildingDepth / 2f;

        for (int f = 0; f < floors; f++)
        {
            GameObject floorObj = new GameObject($"Floor_{f + 1}");
            floorObj.transform.SetParent(root.transform);
            floorObj.transform.localPosition = new Vector3(0, f * floorHeight, 0);

            for (int w = 0; w < windowsPerFloor; w++)
            {
                float spacing = buildingWidth / (windowsPerFloor + 1);
                float posX = -buildingWidth / 2f + spacing * (w + 1);

                GameObject unit = new GameObject($"Window_Balcony_Unit_{w + 1}");
                unit.transform.SetParent(floorObj.transform);
                unit.transform.localPosition = new Vector3(posX, 0, frontZ);

                CreatePrimitive(PrimitiveType.Cube, "Window_Frame", unit.transform,
                    new Vector3(0, 1.6f, -0.05f), new Vector3(1.8f, 1.8f, 0.15f), frameMat);
                CreatePrimitive(PrimitiveType.Cube, "Window_Glass", unit.transform,
                    new Vector3(0, 1.6f, -0.08f), new Vector3(1.6f, 1.6f, 0.16f), glassMat);

                float balWidth = 2.4f;
                float balDepth = 1.0f;
                float railHeight = 0.9f;

                CreatePrimitive(PrimitiveType.Cube, "Balcony_Floor", unit.transform,
                    new Vector3(0, 0.4f, -balDepth / 2f), new Vector3(balWidth, 0.15f, balDepth), frameMat);

                CreatePrimitive(PrimitiveType.Cube, "Rail_Top_Front", unit.transform,
                    new Vector3(0, 0.4f + railHeight, -balDepth + 0.05f), new Vector3(balWidth, 0.08f, 0.08f), frameMat);
                CreatePrimitive(PrimitiveType.Cube, "Rail_Top_Left", unit.transform,
                    new Vector3(-balWidth / 2f + 0.04f, 0.4f + railHeight, -balDepth / 2f), new Vector3(0.08f, 0.08f, balDepth), frameMat);
                CreatePrimitive(PrimitiveType.Cube, "Rail_Top_Right", unit.transform,
                    new Vector3(balWidth / 2f - 0.04f, 0.4f + railHeight, -balDepth / 2f), new Vector3(0.08f, 0.08f, balDepth), frameMat);

                for (int r = 0; r <= 4; r++)
                {
                    float railX = -balWidth / 2f + 0.1f + (balWidth - 0.2f) * (r / 4f);
                    CreatePrimitive(PrimitiveType.Cube, $"Rail_Bar_{r}", unit.transform,
                        new Vector3(railX, 0.4f + railHeight / 2f, -balDepth + 0.05f), new Vector3(0.05f, railHeight, 0.05f), frameMat);
                }

                GameObject potGroup = new GameObject("FlowerPot");
                potGroup.transform.SetParent(unit.transform);
                potGroup.transform.localPosition = new Vector3(balWidth / 2f - 0.35f, 0.475f, -balDepth / 2f);

                CreatePrimitive(PrimitiveType.Cylinder, "Pot_Body", potGroup.transform,
                    new Vector3(0, 0.15f, 0), new Vector3(0.32f, 0.15f, 0.32f), potMat);

                CreatePrimitive(PrimitiveType.Sphere, "Plant_Leaves_Main", potGroup.transform,
                    new Vector3(0, 0.38f, 0), new Vector3(0.42f, 0.35f, 0.42f), plantMat);
                CreatePrimitive(PrimitiveType.Sphere, "Plant_Leaves_Sub", potGroup.transform,
                    new Vector3(0.1f, 0.48f, -0.05f), new Vector3(0.28f, 0.28f, 0.28f), plantMat);
            }
        }

        Selection.activeGameObject = root;
        if (SceneView.lastActiveSceneView != null)
            SceneView.lastActiveSceneView.FrameSelected();
    }

    private static GameObject CreatePrimitive(PrimitiveType type, string name, Transform parent, Vector3 localPos, Vector3 scale, Material mat)
    {
        GameObject obj = GameObject.CreatePrimitive(type);
        obj.name = name;
        obj.transform.SetParent(parent);
        obj.transform.localPosition = localPos;
        obj.transform.localScale = scale;
        obj.GetComponent<Renderer>().sharedMaterial = mat;
        return obj;
    }

    private static Material CreateMat(Shader shader, Color color)
    {
        Material mat = new Material(shader);
        mat.color = color;
        return mat;
    }
}

// 씬 뷰에서 화분이나 창문을 클릭해도 최상위 건물이 먼저 잡히도록 하는 속성
[SelectionBase]
public class BuildingRootMarker : MonoBehaviour { }


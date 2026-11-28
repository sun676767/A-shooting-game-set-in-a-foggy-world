using UnityEngine;
using UnityEditor;

public class SciFiWeaponGenerator_URP_90 : EditorWindow
{
    private Vector3 spawnOffset = Vector3.zero;
    private float weaponSpacing = 2.2f;
    private float emissionIntensity = 2.0f;

    [MenuItem("Tools/URP 3D Weapon Generator (90 Parts)")]
    public static void ShowWindow()
    {
        GetWindow<SciFiWeaponGenerator_URP_90>("URP Weapon Generator");
    }

    private void OnGUI()
    {
        GUILayout.Space(10);
        EditorGUILayout.LabelField("URP 3D 기본 도형 무기 생성기 (각 30개 / 총 90개)", EditorStyles.boldLabel);
        EditorGUILayout.HelpBox("바주카포(30개), 화염방사기(30개), 레이저총(30개)을 URP Lit 머티리얼과 기본 3D 도형으로 생성합니다.", MessageType.Info);

        GUILayout.Space(10);
        EditorGUILayout.BeginVertical("box");
        spawnOffset = EditorGUILayout.Vector3Field("생성 시작 위치", spawnOffset);
        weaponSpacing = EditorGUILayout.Slider("무기 간격", weaponSpacing, 1.5f, 5.0f);
        emissionIntensity = EditorGUILayout.Slider("발광 강도 (Emission)", emissionIntensity, 0.5f, 5.0f);
        EditorGUILayout.EndVertical();

        GUILayout.Space(12);
        EditorGUILayout.LabelField("개별 무기 생성 (각 30개 도형)", EditorStyles.boldLabel);
        EditorGUILayout.BeginHorizontal();
        if (GUILayout.Button("바주카포 (30개)", GUILayout.Height(32)))
        {
            CreateBazooka(spawnOffset);
        }
        if (GUILayout.Button("화염방사기 (30개)", GUILayout.Height(32)))
        {
            CreateFlamethrower(spawnOffset + Vector3.right * weaponSpacing);
        }
        if (GUILayout.Button("레이저총 (30개)", GUILayout.Height(32)))
        {
            CreateLaserGun(spawnOffset + Vector3.right * weaponSpacing * 2f);
        }
        EditorGUILayout.EndHorizontal();

        GUILayout.Space(10);
        GUI.backgroundColor = new Color(0.35f, 0.8f, 1f);
        if (GUILayout.Button("3종 무기 모두 생성 (총 90개 도형)", GUILayout.Height(42)))
        {
            CreateBazooka(spawnOffset);
            CreateFlamethrower(spawnOffset + Vector3.right * weaponSpacing);
            CreateLaserGun(spawnOffset + Vector3.right * weaponSpacing * 2f);
        }
        GUI.backgroundColor = Color.white;
    }

    // =========================================================================
    // 1. 바주카포 (30개 도형)
    // =========================================================================
    private void CreateBazooka(Vector3 position)
    {
        GameObject root = new GameObject("Bazooka_URP_30Parts");
        root.transform.position = position;
        Undo.RegisterCreatedObjectUndo(root, "Create URP Bazooka 30");

        Color olive = new Color(0.28f, 0.35f, 0.22f);
        Color darkOlive = new Color(0.18f, 0.23f, 0.14f);
        Color darkMetal = new Color(0.18f, 0.19f, 0.21f);
        Color steel = new Color(0.45f, 0.48f, 0.52f);
        Color warheadRed = new Color(0.8f, 0.18f, 0.15f);
        Color hazardYellow = new Color(0.95f, 0.72f, 0.1f);

        // [포신 및 구조 1~8]
        CreatePart(PrimitiveType.Cylinder, "01_MainTube", root.transform, new Vector3(0, 0, 0), new Vector3(90, 0, 0), new Vector3(0.22f, 0.95f, 0.22f), olive, 0.3f, 0.4f);
        CreatePart(PrimitiveType.Cylinder, "02_InnerBarrel", root.transform, new Vector3(0, 0, 0.02f), new Vector3(90, 0, 0), new Vector3(0.17f, 0.96f, 0.17f), darkMetal, 0.7f, 0.6f);
        CreatePart(PrimitiveType.Cylinder, "03_FrontMuzzleRing", root.transform, new Vector3(0, 0, 0.95f), new Vector3(90, 0, 0), new Vector3(0.27f, 0.05f, 0.27f), darkMetal, 0.6f, 0.5f);
        CreatePart(PrimitiveType.Cylinder, "04_FrontReinforceBand", root.transform, new Vector3(0, 0, 0.65f), new Vector3(90, 0, 0), new Vector3(0.245f, 0.04f, 0.245f), darkOlive, 0.4f, 0.4f);
        CreatePart(PrimitiveType.Cylinder, "05_MidReinforceBand", root.transform, new Vector3(0, 0, 0.05f), new Vector3(90, 0, 0), new Vector3(0.245f, 0.04f, 0.245f), darkOlive, 0.4f, 0.4f);
        CreatePart(PrimitiveType.Cylinder, "06_RearReinforceBand", root.transform, new Vector3(0, 0, -0.55f), new Vector3(90, 0, 0), new Vector3(0.245f, 0.04f, 0.245f), darkOlive, 0.4f, 0.4f);
        CreatePart(PrimitiveType.Cylinder, "07_RearBlastCone", root.transform, new Vector3(0, 0, -0.95f), new Vector3(90, 0, 0), new Vector3(0.30f, 0.06f, 0.30f), darkMetal, 0.6f, 0.5f);
        CreatePart(PrimitiveType.Cylinder, "08_RearHazardStripe", root.transform, new Vector3(0, 0, -0.82f), new Vector3(90, 0, 0), new Vector3(0.235f, 0.03f, 0.235f), hazardYellow, 0.2f, 0.5f);

        // [탄두 어셈블리 9~13]
        CreatePart(PrimitiveType.Cylinder, "09_RocketBooster", root.transform, new Vector3(0, 0, 0.98f), new Vector3(90, 0, 0), new Vector3(0.14f, 0.08f, 0.14f), steel, 0.8f, 0.7f);
        CreatePart(PrimitiveType.Sphere, "10_WarheadMain", root.transform, new Vector3(0, 0, 1.12f), Vector3.zero, new Vector3(0.19f, 0.19f, 0.32f), warheadRed, 0.3f, 0.6f);
        CreatePart(PrimitiveType.Cylinder, "11_WarheadTip", root.transform, new Vector3(0, 0, 1.28f), new Vector3(90, 0, 0), new Vector3(0.05f, 0.05f, 0.05f), steel, 0.9f, 0.8f);
        CreatePart(PrimitiveType.Cube, "12_WarheadFin_H", root.transform, new Vector3(0, 0, 0.96f), Vector3.zero, new Vector3(0.22f, 0.015f, 0.08f), darkMetal, 0.6f, 0.5f);
        CreatePart(PrimitiveType.Cube, "13_WarheadFin_V", root.transform, new Vector3(0, 0, 0.96f), Vector3.zero, new Vector3(0.015f, 0.22f, 0.08f), darkMetal, 0.6f, 0.5f);

        // [조준경 시스템 14~20]
        CreatePart(PrimitiveType.Cube, "14_ScopeBracketBase", root.transform, new Vector3(0.13f, 0.06f, 0.18f), Vector3.zero, new Vector3(0.10f, 0.05f, 0.18f), darkMetal, 0.6f, 0.5f);
        CreatePart(PrimitiveType.Cube, "15_ScopeRiser", root.transform, new Vector3(0.18f, 0.10f, 0.18f), Vector3.zero, new Vector3(0.04f, 0.07f, 0.14f), darkMetal, 0.6f, 0.5f);
        CreatePart(PrimitiveType.Cylinder, "16_ScopeTube", root.transform, new Vector3(0.18f, 0.15f, 0.18f), new Vector3(90, 0, 0), new Vector3(0.07f, 0.18f, 0.07f), darkMetal, 0.5f, 0.6f);
        CreatePart(PrimitiveType.Cylinder, "17_ScopeFrontHood", root.transform, new Vector3(0.18f, 0.15f, 0.35f), new Vector3(90, 0, 0), new Vector3(0.085f, 0.04f, 0.085f), darkMetal, 0.5f, 0.6f);
        CreatePart(PrimitiveType.Sphere, "18_ScopeLens", root.transform, new Vector3(0.18f, 0.15f, 0.37f), Vector3.zero, new Vector3(0.065f, 0.065f, 0.02f), Color.cyan, 0.1f, 0.9f, true, Color.cyan);
        CreatePart(PrimitiveType.Cylinder, "19_ScopeTopTurret", root.transform, new Vector3(0.18f, 0.20f, 0.18f), Vector3.zero, new Vector3(0.03f, 0.02f, 0.03f), steel, 0.8f, 0.7f);
        CreatePart(PrimitiveType.Cylinder, "20_ScopeSideTurret", root.transform, new Vector3(0.23f, 0.15f, 0.18f), new Vector3(0, 0, 90), new Vector3(0.03f, 0.02f, 0.03f), steel, 0.8f, 0.7f);

        // [손잡이, 방아쇠, 견착대 및 디테일 21~30]
        CreatePart(PrimitiveType.Cube, "21_FrontGripBase", root.transform, new Vector3(0, -0.12f, 0.38f), Vector3.zero, new Vector3(0.07f, 0.04f, 0.12f), darkMetal, 0.6f, 0.5f);
        CreatePart(PrimitiveType.Cylinder, "22_FrontGripHandle", root.transform, new Vector3(0, -0.22f, 0.36f), new Vector3(12, 0, 0), new Vector3(0.055f, 0.10f, 0.065f), darkMetal, 0.2f, 0.3f);
        CreatePart(PrimitiveType.Cube, "23_TriggerHousing", root.transform, new Vector3(0, -0.12f, -0.02f), Vector3.zero, new Vector3(0.07f, 0.05f, 0.16f), darkMetal, 0.6f, 0.5f);
        CreatePart(PrimitiveType.Cube, "24_TriggerGrip", root.transform, new Vector3(0, -0.22f, -0.05f), new Vector3(16, 0, 0), new Vector3(0.055f, 0.18f, 0.075f), darkMetal, 0.2f, 0.3f);
        CreatePart(PrimitiveType.Cube, "25_TriggerGuard", root.transform, new Vector3(0, -0.17f, 0.02f), Vector3.zero, new Vector3(0.02f, 0.06f, 0.08f), steel, 0.7f, 0.6f);
        CreatePart(PrimitiveType.Cube, "26_ShoulderRestMain", root.transform, new Vector3(0, -0.13f, -0.45f), Vector3.zero, new Vector3(0.14f, 0.05f, 0.36f), darkMetal, 0.3f, 0.4f);
        CreatePart(PrimitiveType.Capsule, "27_ShoulderCushion", root.transform, new Vector3(0, -0.155f, -0.45f), new Vector3(90, 0, 0), new Vector3(0.13f, 0.17f, 0.04f), darkOlive, 0.1f, 0.2f);
        CreatePart(PrimitiveType.Cube, "28_CarryHandleFrontPillar", root.transform, new Vector3(0, 0.14f, 0.02f), Vector3.zero, new Vector3(0.03f, 0.07f, 0.04f), darkMetal, 0.6f, 0.5f);
        CreatePart(PrimitiveType.Cube, "29_CarryHandleRearPillar", root.transform, new Vector3(0, 0.14f, -0.24f), Vector3.zero, new Vector3(0.03f, 0.07f, 0.04f), darkMetal, 0.6f, 0.5f);
        CreatePart(PrimitiveType.Cube, "30_CarryHandleTopBar", root.transform, new Vector3(0, 0.18f, -0.11f), Vector3.zero, new Vector3(0.04f, 0.03f, 0.30f), olive, 0.3f, 0.4f);
    }

    // =========================================================================
    // 2. 화염방사기 (30개 도형)
    // =========================================================================
    private void CreateFlamethrower(Vector3 position)
    {
        GameObject root = new GameObject("Flamethrower_URP_30Parts");
        root.transform.position = position;
        Undo.RegisterCreatedObjectUndo(root, "Create URP Flamethrower 30");

        Color bodyYellow = new Color(0.88f, 0.62f, 0.12f);
        Color tankRed = new Color(0.82f, 0.18f, 0.12f);
        Color darkMetal = new Color(0.18f, 0.19f, 0.22f);
        Color brass = new Color(0.78f, 0.60f, 0.25f);
        Color flameOrange = new Color(1.0f, 0.42f, 0.05f);

        // [메인 몸체 및 프레임 1~7]
        CreatePart(PrimitiveType.Cube, "01_MainReceiver", root.transform, new Vector3(0, 0.02f, 0.0f), Vector3.zero, new Vector3(0.16f, 0.18f, 0.68f), bodyYellow, 0.4f, 0.5f);
        CreatePart(PrimitiveType.Cube, "02_UpperShroud", root.transform, new Vector3(0, 0.12f, 0.05f), Vector3.zero, new Vector3(0.12f, 0.05f, 0.55f), darkMetal, 0.6f, 0.5f);
        CreatePart(PrimitiveType.Cube, "03_FrontBlock", root.transform, new Vector3(0, 0.02f, 0.38f), Vector3.zero, new Vector3(0.18f, 0.20f, 0.12f), darkMetal, 0.7f, 0.6f);
        CreatePart(PrimitiveType.Cube, "04_SideVent_L", root.transform, new Vector3(-0.085f, 0.04f, 0.10f), Vector3.zero, new Vector3(0.02f, 0.08f, 0.35f), darkMetal, 0.6f, 0.5f);
        CreatePart(PrimitiveType.Cube, "05_SideVent_R", root.transform, new Vector3(0.085f, 0.04f, 0.10f), Vector3.zero, new Vector3(0.02f, 0.08f, 0.35f), darkMetal, 0.6f, 0.5f);
        CreatePart(PrimitiveType.Cylinder, "06_PressureGaugeBody", root.transform, new Vector3(0, 0.16f, -0.15f), Vector3.zero, new Vector3(0.08f, 0.025f, 0.08f), brass, 0.8f, 0.7f);
        CreatePart(PrimitiveType.Cylinder, "07_PressureGaugeDial", root.transform, new Vector3(0, 0.186f, -0.15f), Vector3.zero, new Vector3(0.065f, 0.005f, 0.065f), Color.white, 0.1f, 0.8f);

        // [연료 탱크 어셈블리 8~15]
        CreatePart(PrimitiveType.Capsule, "08_FuelTank_L", root.transform, new Vector3(-0.095f, -0.16f, 0.06f), new Vector3(90, 0, 0), new Vector3(0.14f, 0.26f, 0.14f), tankRed, 0.3f, 0.6f);
        CreatePart(PrimitiveType.Capsule, "09_FuelTank_R", root.transform, new Vector3(0.095f, -0.16f, 0.06f), new Vector3(90, 0, 0), new Vector3(0.14f, 0.26f, 0.14f), tankRed, 0.3f, 0.6f);
        CreatePart(PrimitiveType.Cube, "10_TankClampFront", root.transform, new Vector3(0, -0.14f, 0.20f), Vector3.zero, new Vector3(0.30f, 0.04f, 0.05f), darkMetal, 0.7f, 0.5f);
        CreatePart(PrimitiveType.Cube, "11_TankClampRear", root.transform, new Vector3(0, -0.14f, -0.08f), Vector3.zero, new Vector3(0.30f, 0.04f, 0.05f), darkMetal, 0.7f, 0.5f);
        CreatePart(PrimitiveType.Cylinder, "12_FuelPipe_L", root.transform, new Vector3(-0.095f, -0.06f, 0.28f), new Vector3(45, 0, 0), new Vector3(0.03f, 0.08f, 0.03f), brass, 0.8f, 0.7f);
        CreatePart(PrimitiveType.Cylinder, "13_FuelPipe_R", root.transform, new Vector3(0.095f, -0.06f, 0.28f), new Vector3(45, 0, 0), new Vector3(0.03f, 0.08f, 0.03f), brass, 0.8f, 0.7f);
        CreatePart(PrimitiveType.Cylinder, "14_RegulatorValve_L", root.transform, new Vector3(-0.18f, -0.16f, 0.06f), new Vector3(0, 0, 90), new Vector3(0.05f, 0.02f, 0.05f), bodyYellow, 0.4f, 0.5f);
        CreatePart(PrimitiveType.Cylinder, "15_RegulatorValve_R", root.transform, new Vector3(0.18f, -0.16f, 0.06f), new Vector3(0, 0, 90), new Vector3(0.05f, 0.02f, 0.05f), bodyYellow, 0.4f, 0.5f);

        // [방사 노즐 및 방열 커버 16~23]
        CreatePart(PrimitiveType.Cylinder, "16_MainNozzlePipe", root.transform, new Vector3(0, 0.03f, 0.65f), new Vector3(90, 0, 0), new Vector3(0.075f, 0.28f, 0.075f), darkMetal, 0.8f, 0.6f);
        CreatePart(PrimitiveType.Cylinder, "17_HeatShieldTube", root.transform, new Vector3(0, 0.03f, 0.56f), new Vector3(90, 0, 0), new Vector3(0.12f, 0.14f, 0.12f), brass, 0.7f, 0.6f);
        CreatePart(PrimitiveType.Cylinder, "18_HeatShieldRing1", root.transform, new Vector3(0, 0.03f, 0.46f), new Vector3(90, 0, 0), new Vector3(0.135f, 0.015f, 0.135f), darkMetal, 0.7f, 0.6f);
        CreatePart(PrimitiveType.Cylinder, "19_HeatShieldRing2", root.transform, new Vector3(0, 0.03f, 0.56f), new Vector3(90, 0, 0), new Vector3(0.135f, 0.015f, 0.135f), darkMetal, 0.7f, 0.6f);
        CreatePart(PrimitiveType.Cylinder, "20_HeatShieldRing3", root.transform, new Vector3(0, 0.03f, 0.66f), new Vector3(90, 0, 0), new Vector3(0.135f, 0.015f, 0.135f), darkMetal, 0.7f, 0.6f);
        CreatePart(PrimitiveType.Cylinder, "21_NozzleTipBell", root.transform, new Vector3(0, 0.03f, 0.93f), new Vector3(90, 0, 0), new Vector3(0.11f, 0.04f, 0.11f), darkMetal, 0.8f, 0.7f);
        CreatePart(PrimitiveType.Cube, "22_IgniterArm", root.transform, new Vector3(0, -0.05f, 0.78f), Vector3.zero, new Vector3(0.03f, 0.03f, 0.24f), darkMetal, 0.7f, 0.5f);
        CreatePart(PrimitiveType.Sphere, "23_PilotFlame", root.transform, new Vector3(0, -0.04f, 0.94f), Vector3.zero, new Vector3(0.06f, 0.06f, 0.06f), flameOrange, 0.0f, 1.0f, true, flameOrange);

        // [손잡이, 개머리판 및 조준기 24~30]
        CreatePart(PrimitiveType.Cube, "24_PistolGrip", root.transform, new Vector3(0, -0.16f, -0.24f), new Vector3(16, 0, 0), new Vector3(0.055f, 0.18f, 0.075f), darkMetal, 0.2f, 0.3f);
        CreatePart(PrimitiveType.Cube, "25_TriggerGuard", root.transform, new Vector3(0, -0.11f, -0.17f), Vector3.zero, new Vector3(0.02f, 0.05f, 0.08f), brass, 0.8f, 0.6f);
        CreatePart(PrimitiveType.Cube, "26_TopCarryHandle", root.transform, new Vector3(0, 0.19f, 0.12f), Vector3.zero, new Vector3(0.04f, 0.03f, 0.24f), darkMetal, 0.6f, 0.5f);
        CreatePart(PrimitiveType.Cube, "27_HandleSupportF", root.transform, new Vector3(0, 0.15f, 0.22f), Vector3.zero, new Vector3(0.035f, 0.06f, 0.035f), darkMetal, 0.6f, 0.5f);
        CreatePart(PrimitiveType.Cube, "28_HandleSupportR", root.transform, new Vector3(0, 0.15f, 0.02f), Vector3.zero, new Vector3(0.035f, 0.06f, 0.035f), darkMetal, 0.6f, 0.5f);
        CreatePart(PrimitiveType.Cube, "29_StockNeck", root.transform, new Vector3(0, 0.0f, -0.46f), Vector3.zero, new Vector3(0.06f, 0.09f, 0.26f), darkMetal, 0.6f, 0.5f);
        CreatePart(PrimitiveType.Cube, "30_StockButtpad", root.transform, new Vector3(0, -0.02f, -0.60f), Vector3.zero, new Vector3(0.075f, 0.18f, 0.05f), bodyYellow, 0.3f, 0.4f);
    }

    // =========================================================================
    // 3. 레이저총 (30개 도형)
    // =========================================================================
    private void CreateLaserGun(Vector3 position)
    {
        GameObject root = new GameObject("LaserGun_URP_30Parts");
        root.transform.position = position;
        Undo.RegisterCreatedObjectUndo(root, "Create URP LaserGun 30");

        Color whiteArmor = new Color(0.92f, 0.94f, 0.96f);
        Color lightGray = new Color(0.72f, 0.75f, 0.80f);
        Color darkTech = new Color(0.16f, 0.18f, 0.22f);
        Color laserCyan = new Color(0.05f, 0.85f, 1.0f);

        // [유선형 메인 바디 1~8]
        CreatePart(PrimitiveType.Capsule, "01_UpperHull", root.transform, new Vector3(0, 0.06f, 0.06f), new Vector3(90, 0, 0), new Vector3(0.16f, 0.40f, 0.15f), whiteArmor, 0.2f, 0.75f);
        CreatePart(PrimitiveType.Cube, "02_LowerChassis", root.transform, new Vector3(0, -0.04f, 0.05f), Vector3.zero, new Vector3(0.11f, 0.11f, 0.68f), darkTech, 0.7f, 0.6f);
        CreatePart(PrimitiveType.Cube, "03_SideArmor_L", root.transform, new Vector3(-0.075f, 0.03f, 0.12f), Vector3.zero, new Vector3(0.03f, 0.09f, 0.45f), whiteArmor, 0.2f, 0.75f);
        CreatePart(PrimitiveType.Cube, "04_SideArmor_R", root.transform, new Vector3(0.075f, 0.03f, 0.12f), Vector3.zero, new Vector3(0.03f, 0.09f, 0.45f), whiteArmor, 0.2f, 0.75f);
        CreatePart(PrimitiveType.Cube, "05_SideGlowStrip_L", root.transform, new Vector3(-0.092f, 0.03f, 0.15f), Vector3.zero, new Vector3(0.008f, 0.015f, 0.36f), laserCyan, 0.0f, 1.0f, true, laserCyan);
        CreatePart(PrimitiveType.Cube, "06_SideGlowStrip_R", root.transform, new Vector3(0.092f, 0.03f, 0.15f), Vector3.zero, new Vector3(0.008f, 0.015f, 0.36f), laserCyan, 0.0f, 1.0f, true, laserCyan);
        CreatePart(PrimitiveType.Cube, "07_UnderBarrelRail", root.transform, new Vector3(0, -0.105f, 0.22f), Vector3.zero, new Vector3(0.05f, 0.025f, 0.30f), lightGray, 0.6f, 0.6f);
        CreatePart(PrimitiveType.Capsule, "08_ForegripPod", root.transform, new Vector3(0, -0.14f, 0.26f), new Vector3(90, 0, 0), new Vector3(0.06f, 0.11f, 0.05f), darkTech, 0.4f, 0.5f);

        // [플라즈마 에너지 코어 및 배터리 9~14]
        CreatePart(PrimitiveType.Cylinder, "09_EnergyCoreChamber", root.transform, new Vector3(0, 0.04f, -0.02f), new Vector3(90, 0, 0), new Vector3(0.175f, 0.11f, 0.175f), laserCyan, 0.0f, 1.0f, true, laserCyan);
        CreatePart(PrimitiveType.Cylinder, "10_CoreRingFront", root.transform, new Vector3(0, 0.04f, 0.09f), new Vector3(90, 0, 0), new Vector3(0.185f, 0.02f, 0.185f), darkTech, 0.8f, 0.7f);
        CreatePart(PrimitiveType.Cylinder, "11_CoreRingRear", root.transform, new Vector3(0, 0.04f, -0.13f), new Vector3(90, 0, 0), new Vector3(0.185f, 0.02f, 0.185f), darkTech, 0.8f, 0.7f);
        CreatePart(PrimitiveType.Cube, "12_BottomBatteryPack", root.transform, new Vector3(0, -0.14f, -0.02f), Vector3.zero, new Vector3(0.08f, 0.12f, 0.14f), lightGray, 0.5f, 0.6f);
        CreatePart(PrimitiveType.Cube, "13_BatteryGlowCell", root.transform, new Vector3(0, -0.15f, -0.02f), Vector3.zero, new Vector3(0.086f, 0.04f, 0.10f), laserCyan, 0.0f, 1.0f, true, laserCyan);
        CreatePart(PrimitiveType.Cylinder, "14_TopCapacitor", root.transform, new Vector3(0, 0.14f, -0.02f), new Vector3(0, 0, 90), new Vector3(0.05f, 0.08f, 0.05f), lightGray, 0.7f, 0.7f);

        // [레이저 총열 및 방열 핀 15~23]
        CreatePart(PrimitiveType.Cylinder, "15_InnerLaserBarrel", root.transform, new Vector3(0, 0.04f, 0.62f), new Vector3(90, 0, 0), new Vector3(0.045f, 0.25f, 0.045f), laserCyan, 0.0f, 1.0f, true, laserCyan);
        CreatePart(PrimitiveType.Cylinder, "16_OuterBarrelShroud", root.transform, new Vector3(0, 0.04f, 0.52f), new Vector3(90, 0, 0), new Vector3(0.075f, 0.12f, 0.075f), darkTech, 0.8f, 0.7f);
        CreatePart(PrimitiveType.Cube, "17_CoolingFin_1", root.transform, new Vector3(0, 0.04f, 0.50f), Vector3.zero, new Vector3(0.14f, 0.14f, 0.02f), whiteArmor, 0.3f, 0.75f);
        CreatePart(PrimitiveType.Cube, "18_CoolingFin_2", root.transform, new Vector3(0, 0.04f, 0.56f), Vector3.zero, new Vector3(0.13f, 0.13f, 0.02f), whiteArmor, 0.3f, 0.75f);
        CreatePart(PrimitiveType.Cube, "19_CoolingFin_3", root.transform, new Vector3(0, 0.04f, 0.62f), Vector3.zero, new Vector3(0.12f, 0.12f, 0.02f), whiteArmor, 0.3f, 0.75f);
        CreatePart(PrimitiveType.Cube, "20_CoolingFin_4", root.transform, new Vector3(0, 0.04f, 0.68f), Vector3.zero, new Vector3(0.11f, 0.11f, 0.02f), whiteArmor, 0.3f, 0.75f);
        CreatePart(PrimitiveType.Cube, "21_MuzzleProngTop", root.transform, new Vector3(0, 0.085f, 0.80f), Vector3.zero, new Vector3(0.03f, 0.02f, 0.14f), darkTech, 0.8f, 0.7f);
        CreatePart(PrimitiveType.Cube, "22_MuzzleProngBottom", root.transform, new Vector3(0, -0.005f, 0.80f), Vector3.zero, new Vector3(0.03f, 0.02f, 0.14f), darkTech, 0.8f, 0.7f);
        CreatePart(PrimitiveType.Sphere, "23_MuzzleEmitterOrb", root.transform, new Vector3(0, 0.04f, 0.86f), Vector3.zero, new Vector3(0.065f, 0.065f, 0.065f), laserCyan, 0.0f, 1.0f, true, laserCyan);

        // [홀로그램 조준기, 손잡이 및 개머리판 24~30]
        CreatePart(PrimitiveType.Cube, "24_HoloSightBase", root.transform, new Vector3(0, 0.14f, 0.18f), Vector3.zero, new Vector3(0.06f, 0.03f, 0.16f), darkTech, 0.7f, 0.6f);
        CreatePart(PrimitiveType.Cube, "25_HoloSightHood", root.transform, new Vector3(0, 0.18f, 0.18f), Vector3.zero, new Vector3(0.065f, 0.06f, 0.12f), whiteArmor, 0.2f, 0.75f);
        CreatePart(PrimitiveType.Cube, "26_HoloReticleGlass", root.transform, new Vector3(0, 0.18f, 0.18f), Vector3.zero, new Vector3(0.045f, 0.04f, 0.01f), laserCyan, 0.0f, 1.0f, true, laserCyan);
        CreatePart(PrimitiveType.Cube, "27_PistolGrip", root.transform, new Vector3(0, -0.16f, -0.18f), new Vector3(15, 0, 0), new Vector3(0.05f, 0.19f, 0.075f), darkTech, 0.3f, 0.4f);
        CreatePart(PrimitiveType.Cube, "28_StockUpperStrut", root.transform, new Vector3(0, 0.03f, -0.44f), Vector3.zero, new Vector3(0.05f, 0.05f, 0.30f), whiteArmor, 0.2f, 0.75f);
        CreatePart(PrimitiveType.Cube, "29_StockLowerStrut", root.transform, new Vector3(0, -0.06f, -0.44f), new Vector3(-12, 0, 0), new Vector3(0.04f, 0.04f, 0.28f), darkTech, 0.7f, 0.6f);
        CreatePart(PrimitiveType.Cube, "30_StockButtplate", root.transform, new Vector3(0, -0.02f, -0.59f), Vector3.zero, new Vector3(0.065f, 0.17f, 0.045f), whiteArmor, 0.2f, 0.75f);
    }

    // =========================================================================
    // URP 전용 기본 도형 생성 및 Lit 머티리얼 세팅 헬퍼
    // =========================================================================
    private GameObject CreatePart(
        PrimitiveType type,
        string partName,
        Transform parent,
        Vector3 localPos,
        Vector3 localRot,
        Vector3 localScale,
        Color baseColor,
        float metallic = 0.2f,
        float smoothness = 0.5f,
        bool isEmissive = false,
        Color emissionColor = default)
    {
        GameObject obj = GameObject.CreatePrimitive(type);
        obj.name = partName;
        obj.transform.SetParent(parent);
        obj.transform.localPosition = localPos;
        obj.transform.localEulerAngles = localRot;
        obj.transform.localScale = localScale;

        Renderer renderer = obj.GetComponent<Renderer>();
        if (renderer != null)
        {
            Shader urpLit = Shader.Find("Universal Render Pipeline/Lit");
            if (urpLit == null)
            {
                Debug.LogWarning("URP Lit 셰이더를 찾을 수 없어 기본 셰이더로 대체합니다.");
                urpLit = Shader.Find("Standard");
            }

            Material mat = new Material(urpLit);
            mat.SetColor("_BaseColor", baseColor);
            mat.SetFloat("_Metallic", metallic);
            mat.SetFloat("_Smoothness", smoothness);

            if (isEmissive)
            {
                mat.EnableKeyword("_EMISSION");
                mat.SetColor("_EmissionColor", emissionColor * emissionIntensity);
            }

            renderer.sharedMaterial = mat;
        }

        return obj;
    }
}

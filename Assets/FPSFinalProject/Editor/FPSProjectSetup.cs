#if UNITY_EDITOR
using UnityEngine;
using UnityEngine.UI;
using UnityEditor;
using UnityEditor.SceneManagement;
using FPSFinal;

// [3D 전용] 원클릭 셋업 — 반드시 "3D" 템플릿 프로젝트에서 실행하세요.
// 생성되는 씬은 전부 3D입니다: Perspective 카메라, Cube/Capsule/Cylinder/Sphere
// 메시, Box/Capsule/Sphere Collider, Rigidbody, Directional Light + 그림자,
// 높이가 다른 플랫폼/램프/기둥/상자/드럼통으로 이뤄진 3D 맵 2종.
public static class FPSProjectSetup
{
    const string Root = "Assets/FPSFinalProject";

    [MenuItem("FPS Final Project/1. Setup Complete 3D Scene (One Click)")]
    public static void Setup()
    {
        var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
        // 3D 환경: 하늘(Skybox) + 안개 + 주변광
        var sky = Shader.Find("Skybox/Procedural");
        if (sky != null)
        {
            var skyMat = new Material(sky);
            RenderSettings.skybox = skyMat;
        }
        RenderSettings.ambientLight = new Color(0.55f, 0.58f, 0.65f);
        RenderSettings.fog = true;
        RenderSettings.fogMode = FogMode.Linear;
        RenderSettings.fogStartDistance = 35f;
        RenderSettings.fogEndDistance = 95f;
        // Materials
        var matGround = MakeMat("Mat_Ground", new Color(0.32f, 0.34f, 0.32f));
        var matWallA = MakeMat("Mat_WallA", new Color(0.2f, 0.4f, 0.8f));
        var matWallB = MakeMat("Mat_WallB", new Color(0.8f, 0.45f, 0.2f));
        var matCrate = MakeMat("Mat_Crate", new Color(0.55f, 0.4f, 0.22f));
        var matBarrel = MakeMat("Mat_Barrel", new Color(0.15f, 0.55f, 0.3f));
        var matMetal = MakeMat("Mat_Metal", new Color(0.25f, 0.25f, 0.28f));
        var matEnemy = MakeMat("Mat_Enemy", Color.red);
        var matBoss = MakeMat("Mat_Boss", new Color(0.6f, 0f, 0.8f));
        var matDark = MakeMat("Mat_Dark", new Color(0.12f, 0.12f, 0.14f));
        // Prefabs (복합 3D 모델)
        var enemyPrefab = MakeEnemyPrefab("EnemyPrefab", matEnemy, matDark, false);
        var bossPrefab = MakeEnemyPrefab("BossPrefab", matBoss, matDark, true);
        var grenadePrefab = MakeGrenadePrefab(matMetal);
        // Light + Managers
        var lightGo = new GameObject("Directional Light");
        var dl = lightGo.AddComponent<Light>();
        dl.type = LightType.Directional; dl.intensity = 1.15f;
        dl.shadows = LightShadows.Soft;
        lightGo.transform.rotation = Quaternion.Euler(50, -30, 0);
        var gmGo = new GameObject("GameManager"); gmGo.AddComponent<GameManager>();
        // [무료 에셋] 사운드/에셋 다리 — 에셋이 없어도 빈 채로 동작 (폴백)
        var amGo = new GameObject("AudioManager"); amGo.AddComponent<AudioManager>();
        var bridgeGo = new GameObject("FreeAssetBridge"); bridgeGo.AddComponent<FreeAssetBridge>();
        var uiGo = new GameObject("UIManager"); var ui = uiGo.AddComponent<UIManager>();
        var waveGo = new GameObject("WaveManager");
        var wave = waveGo.AddComponent<WaveManager>();
        wave.enemyPrefab = enemyPrefab; wave.bossPrefab = bossPrefab;
        var mapGo = new GameObject("MapManager"); var maps = mapGo.AddComponent<MapManager>();
        // Maps (높이 차이가 있는 3D 맵 2종)
        var mapA = BuildMap("MapA_Arena", matGround, matWallA, matCrate, matBarrel, matMetal, false);
        var mapB = BuildMap("MapB_Maze", matGround, matWallB, matCrate, matBarrel, matMetal, true);
        maps.mapA_Root = mapA; maps.mapB_Root = mapB;
        maps.playerSpawnA = MakeSpawn(mapA.transform, new Vector3(0, 1.2f, -12), "PlayerSpawn");
        maps.playerSpawnB = MakeSpawn(mapB.transform, new Vector3(-12, 1.2f, -12), "PlayerSpawn");
        maps.spawnPointsA = MakeEnemySpawns(mapA.transform, matBarrel);
        maps.spawnPointsB = MakeEnemySpawns(mapB.transform, matBarrel);
        // Player (복합 3D 총기 포함)
        var player = MakePlayer(grenadePrefab, matDark, matMetal);
        BuildUI(ui, maps);
        maps.SelectMap(MapType.MapA_Arena, false);
        System.IO.Directory.CreateDirectory(Root + "/Scenes");
        EditorSceneManager.SaveScene(scene, Root + "/Scenes/MainScene.unity");
        AssetDatabase.SaveAssets(); AssetDatabase.Refresh();
        EditorUtility.DisplayDialog("FPS Final Project (3D)",
            "3D Setup complete!\n\n1) Open Scenes/MainScene\n2) Press Play\n\n" +
            "무료 에셋 연출을 붙이려면:\n메뉴 2번 가이드 -> 스토어에서 무료 에셋 Import\n" +
            "-> 메뉴 3번 Auto-Link -> 메뉴 4번 모델 적용\n\n" +
            "Keys: WASD/Mouse, 1=MapA, 2=MapB, R=Reload, G=Grenade", "OK");
    }

    static Material MakeMat(string n, Color c)
    {
        System.IO.Directory.CreateDirectory(Root + "/Materials");
        var m = new Material(Shader.Find("Standard")); m.color = c;
        AssetDatabase.CreateAsset(m, $"{Root}/Materials/{n}.mat"); return m;
    }

    static void SetShadow(GameObject go)
    {
        var r = go.GetComponent<Renderer>();
        if (r) { r.castShadow = true; r.receiveShadow = true; }
    }

    // 복합 3D 적 프리팹: 루트(Rigidbody+CapsuleCollider) + 몸통/머리/눈/총 자식 메시
    static GameObject MakeEnemyPrefab(string n, Material mat, Material dark, bool boss)
    {
        var root = new GameObject(n); root.tag = "Enemy";
        var col = root.AddComponent<CapsuleCollider>();
        col.center = new Vector3(0, 1f, 0); col.height = 2f; col.radius = 0.4f;
        var rb = root.AddComponent<Rigidbody>();
        rb.useGravity = true;
        rb.constraints = RigidbodyConstraints.FreezeRotation;
        AddPart(root.transform, PrimitiveType.Capsule, "Body",
            new Vector3(0, 1f, 0), new Vector3(0.8f, 1f, 0.8f), mat);
        AddPart(root.transform, PrimitiveType.Sphere, "Head",
            new Vector3(0, 2.15f, 0), Vector3.one * 0.55f, mat);
        AddPart(root.transform, PrimitiveType.Sphere, "EyeL",
            new Vector3(-0.11f, 2.2f, 0.24f), Vector3.one * 0.09f, dark);
        AddPart(root.transform, PrimitiveType.Sphere, "EyeR",
            new Vector3(0.11f, 2.2f, 0.24f), Vector3.one * 0.09f, dark);
        AddPart(root.transform, PrimitiveType.Cube, "GunBody",
            new Vector3(0.35f, 1.25f, 0.35f), new Vector3(0.12f, 0.15f, 0.6f), dark);
        if (boss) root.AddComponent<BossEnemy>(); else root.AddComponent<Enemy>();
        System.IO.Directory.CreateDirectory(Root + "/Prefabs");
        var prefab = PrefabUtility.SaveAsPrefabAsset(root, $"{Root}/Prefabs/{n}.prefab");
        Object.DestroyImmediate(root); return prefab;
    }

    static void AddPart(Transform parent, PrimitiveType type, string name,
        Vector3 pos, Vector3 scale, Material mat)
    {
        var part = GameObject.CreatePrimitive(type);
        part.name = name; part.transform.SetParent(parent);
        part.transform.localPosition = pos; part.transform.localScale = scale;
        var c = part.GetComponent<Collider>(); if (c) Object.DestroyImmediate(c);
        part.GetComponent<Renderer>().material = mat; SetShadow(part);
    }

    static GameObject MakeGrenadePrefab(Material mat)
    {
        var go = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        go.name = "GrenadePrefab"; go.transform.localScale = Vector3.one * 0.25f;
        go.GetComponent<Renderer>().material = mat; SetShadow(go);
        go.AddComponent<Rigidbody>(); go.AddComponent<Grenade>();
        System.IO.Directory.CreateDirectory(Root + "/Prefabs");
        var prefab = PrefabUtility.SaveAsPrefabAsset(go, Root + "/Prefabs/GrenadePrefab.prefab");
        Object.DestroyImmediate(go); return prefab;
    }

    static Transform MakeSpawn(Transform parent, Vector3 pos, string n)
    {
        var g = new GameObject(n); g.transform.SetParent(parent); g.transform.position = pos;
        return g.transform;
    }

    static Transform[] MakeEnemySpawns(Transform parent, Material markerMat)
    {
        Vector3[] pts = { new Vector3(-10, 1, 10), new Vector3(10, 1, 10),
            new Vector3(-10, 1, -2), new Vector3(10, 1, -2), new Vector3(0, 1, 14) };
        var arr = new Transform[pts.Length];
        for (int i = 0; i < pts.Length; i++)
        {
            var g = new GameObject($"SpawnPoint_{i + 1}");
            g.transform.SetParent(parent); g.transform.position = pts[i];
            g.AddComponent<SpawnPoint>(); arr[i] = g.transform;
            // 바닥에 3D 원판 마커 (스폰 위치가 씬에서 바로 보인다)
            var disc = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            disc.name = $"SpawnMarker_{i + 1}"; disc.transform.SetParent(parent);
            disc.transform.position = new Vector3(pts[i].x, 0.06f, pts[i].z);
            disc.transform.localScale = new Vector3(1.4f, 0.06f, 1.4f);
            var dc = disc.GetComponent<Collider>(); if (dc) Object.DestroyImmediate(dc);
            disc.GetComponent<Renderer>().material = markerMat;
        }
        return arr;
    }

    static GameObject BuildMap(string name, Material groundMat, Material wallMat,
        Material crateMat, Material barrelMat, Material metalMat, bool maze)
    {
        var root = new GameObject(name);
        var t = root.transform;
        // 지면: 두께가 있는 3D 박스 (Plane이 아님, BoxCollider로 물리 충돌)
        var ground = GameObject.CreatePrimitive(PrimitiveType.Cube);
        ground.name = "Ground3D"; ground.transform.SetParent(t);
        ground.transform.position = new Vector3(0, -0.5f, 0);
        ground.transform.localScale = new Vector3(40, 1, 40);
        ground.GetComponent<Renderer>().material = groundMat; SetShadow(ground);
        // 외벽 4개 (높이 4)
        CreateWall(t, new Vector3(0, 2f, 20), new Vector3(40, 4, 1), wallMat);
        CreateWall(t, new Vector3(0, 2f, -20), new Vector3(40, 4, 1), wallMat);
        CreateWall(t, new Vector3(20, 2f, 0), new Vector3(1, 4, 40), wallMat);
        CreateWall(t, new Vector3(-20, 2f, 0), new Vector3(1, 4, 40), wallMat);
        if (!maze)
        {
            CreateWall(t, new Vector3(-6, 1, 4), new Vector3(6, 2, 1), wallMat);
            CreateWall(t, new Vector3(6, 1, -4), new Vector3(6, 2, 1), wallMat);
            // 중앙 고지대 플랫폼 + 램프 (올라가서 쏠 수 있는 3D 높이 구조)
            CreatePlatform(t, new Vector3(0, 0, 10), metalMat);
            CreateCrate(t, new Vector3(-9, 0.75f, -6), 1.5f, crateMat);
            CreateCrate(t, new Vector3(-9, 2.25f, -6), 1.5f, crateMat);
            CreateCrate(t, new Vector3(9, 0.75f, 6), 1.5f, crateMat);
            CreateBarrel(t, new Vector3(12, 0.9f, -8), barrelMat);
            CreateBarrel(t, new Vector3(13.2f, 0.9f, -7), barrelMat);
            CreatePillar(t, new Vector3(-14, 0, 12), 5f, metalMat);
            CreatePillar(t, new Vector3(14, 0, 12), 5f, metalMat);
        }
        else
        {
            CreateWall(t, new Vector3(-8, 1.5f, 0), new Vector3(1, 3, 24), wallMat);
            CreateWall(t, new Vector3(4, 1.5f, -6), new Vector3(1, 3, 20), wallMat);
            CreateWall(t, new Vector3(-2, 1.5f, 6), new Vector3(14, 3, 1), wallMat);
            CreateWall(t, new Vector3(10, 1.5f, 8), new Vector3(12, 3, 1), wallMat);
            // 구석 고지대 플랫폼 + 램프
            CreatePlatform(t, new Vector3(13, 0, -13), metalMat);
            CreateCrate(t, new Vector3(-14, 0.75f, 10), 1.5f, crateMat);
            CreateCrate(t, new Vector3(0, 0.75f, -14), 1.5f, crateMat);
            CreateCrate(t, new Vector3(0, 2.25f, -14), 1.5f, crateMat);
            CreateBarrel(t, new Vector3(-4, 0.9f, -10), barrelMat);
            CreateBarrel(t, new Vector3(8, 0.9f, 14), barrelMat);
            CreatePillar(t, new Vector3(-16, 0, -16), 6f, metalMat);
        }
        return root;
    }

    static void CreateWall(Transform p, Vector3 pos, Vector3 scale, Material m)
    {
        var w = GameObject.CreatePrimitive(PrimitiveType.Cube);
        w.transform.SetParent(p); w.transform.position = pos; w.transform.localScale = scale;
        w.GetComponent<Renderer>().material = m; SetShadow(w);
    }
    static void CreateCrate(Transform p, Vector3 pos, float size, Material m)
    {
        var c = GameObject.CreatePrimitive(PrimitiveType.Cube);
        c.name = "Crate"; c.transform.SetParent(p); c.transform.position = pos;
        c.transform.localScale = Vector3.one * size;
        c.GetComponent<Renderer>().material = m; SetShadow(c);
    }
    static void CreateBarrel(Transform p, Vector3 pos, Material m)
    {
        var b = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        b.name = "Barrel"; b.transform.SetParent(p); b.transform.position = pos;
        b.transform.localScale = new Vector3(0.9f, 0.9f, 0.9f);
        b.GetComponent<Renderer>().material = m; SetShadow(b);
    }
    static void CreatePillar(Transform p, Vector3 pos, float height, Material m)
    {
        var c = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        c.name = "Pillar"; c.transform.SetParent(p);
        c.transform.position = new Vector3(pos.x, height / 2f, pos.z);
        c.transform.localScale = new Vector3(1.6f, height / 2f, 1.6f);
        c.GetComponent<Renderer>().material = m; SetShadow(c);
    }
    static void CreatePlatform(Transform p, Vector3 center, Material m)
    {
        var plat = GameObject.CreatePrimitive(PrimitiveType.Cube);
        plat.name = "Platform"; plat.transform.SetParent(p);
        plat.transform.position = new Vector3(center.x, 0.5f, center.z);
        plat.transform.localScale = new Vector3(8, 1, 8);
        plat.GetComponent<Renderer>().material = m; SetShadow(plat);
        // 램프: 기울인 박스 (BoxCollider가 경사면 역할을 한다)
        var ramp = GameObject.CreatePrimitive(PrimitiveType.Cube);
        ramp.name = "Ramp"; ramp.transform.SetParent(p);
        ramp.transform.position = new Vector3(center.x, 0.45f, center.z - 5.6f);
        ramp.transform.localScale = new Vector3(4, 0.25f, 4.6f);
        ramp.transform.rotation = Quaternion.Euler(-24f, 0, 0);
        ramp.GetComponent<Renderer>().material = m; SetShadow(ramp);
    }

    static GameObject MakePlayer(GameObject grenadePrefab, Material bodyMat, Material gunMat)
    {
        var player = new GameObject("Player"); player.tag = "Player";
        player.transform.position = new Vector3(0, 1.2f, -12);
        var cc = player.AddComponent<CharacterController>();
        cc.height = 1.8f; cc.center = new Vector3(0, 0.9f, 0);
        player.AddComponent<PlayerController>(); player.AddComponent<PlayerHealth>();
        // 보이는 3D 몸통 (아래를 내려다보면 보인다, Collider는 제거해 자기충돌 방지)
        AddPart(player.transform, PrimitiveType.Capsule, "BodyMesh",
            new Vector3(0, 0.9f, 0), new Vector3(0.6f, 0.9f, 0.6f), bodyMat);
        var camGo = new GameObject("PlayerCamera"); camGo.tag = "MainCamera";
        camGo.transform.SetParent(player.transform);
        camGo.transform.localPosition = new Vector3(0, 1.6f, 0);
        var cam = camGo.AddComponent<Camera>();
        cam.orthographic = false; cam.fieldOfView = 75f;
        cam.nearClipPlane = 0.05f; cam.farClipPlane = 200f;
        camGo.AddComponent<AudioListener>();
        player.GetComponent<PlayerController>().playerCamera = camGo.transform;
        // 복합 3D 총기: 몸체 + 총열(원기둥) + 조준기 + 손잡이 + 총구
        var weaponGo = new GameObject("Weapon");
        weaponGo.transform.SetParent(camGo.transform);
        weaponGo.transform.localPosition = new Vector3(0.3f, -0.25f, 0.5f);
        AddPart(weaponGo.transform, PrimitiveType.Cube, "GunBody",
            Vector3.zero, new Vector3(0.12f, 0.16f, 0.55f), gunMat);
        var barrel = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        barrel.name = "GunBarrel"; barrel.transform.SetParent(weaponGo.transform);
        barrel.transform.localPosition = new Vector3(0, 0.03f, 0.45f);
        barrel.transform.localScale = new Vector3(0.06f, 0.22f, 0.06f);
        barrel.transform.rotation = Quaternion.Euler(90f, 0, 0);
        var bc = barrel.GetComponent<Collider>(); if (bc) Object.DestroyImmediate(bc);
        barrel.GetComponent<Renderer>().material = gunMat;
        AddPart(weaponGo.transform, PrimitiveType.Cube, "GunSight",
            new Vector3(0, 0.13f, 0.05f), new Vector3(0.04f, 0.08f, 0.12f), gunMat);
        AddPart(weaponGo.transform, PrimitiveType.Cube, "GunGrip",
            new Vector3(0, -0.14f, -0.12f), new Vector3(0.1f, 0.2f, 0.1f), gunMat);
        var muzzle = new GameObject("Muzzle");
        muzzle.transform.SetParent(weaponGo.transform);
        muzzle.transform.localPosition = new Vector3(0, 0.03f, 0.68f);
        var wc = player.AddComponent<WeaponController>();
        wc.fpsCamera = cam; wc.grenadePrefab = grenadePrefab;
        wc.grenadeThrowPoint = camGo.transform; wc.muzzlePoint = muzzle.transform;
        return player;
    }

    static Text MakeText(Transform parent, string txt, Vector2 pos, int size = 22,
        TextAnchor anchor = TextAnchor.UpperLeft)
    {
        var g = new GameObject("Text"); g.transform.SetParent(parent);
        var t = g.AddComponent<Text>(); t.text = txt;
        t.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        if (t.font == null) t.font = Resources.GetBuiltinResource<Font>("Arial.ttf");
        t.fontSize = size; t.color = Color.white; t.alignment = anchor;
        var rt = g.GetComponent<RectTransform>();
        rt.anchorMin = new Vector2(0, 1); rt.anchorMax = new Vector2(0, 1);
        rt.pivot = new Vector2(0, 1); rt.anchoredPosition = pos;
        rt.sizeDelta = new Vector2(500, 40); return t;
    }

    static void BuildUI(UIManager ui, MapManager maps)
    {
        var canvasGo = new GameObject("Canvas");
        var canvas = canvasGo.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvasGo.AddComponent<CanvasScaler>(); canvasGo.AddComponent<GraphicRaycaster>();
        var p = canvasGo.transform;
        ui.waveText = MakeText(p, "Wave: 1 / 3", new Vector2(20, -20));
        ui.enemiesRemainingText = MakeText(p, "Enemies: 0", new Vector2(20, -55));
        ui.scoreText = MakeText(p, "Score: 0", new Vector2(20, -90));
        ui.playerHPText = MakeText(p, "HP: 100 / 100", new Vector2(20, -125));
        ui.ammoText = MakeText(p, "Bullet: 25 / 25", new Vector2(20, -500), 26);
        ui.grenadeText = MakeText(p, "Grenade: 5 / 5  (G)", new Vector2(20, -540), 22);
        var reload = MakeText(p, "Press R to Reload!", new Vector2(300, -300), 28, TextAnchor.MiddleCenter);
        ui.reloadNotiObject = reload.gameObject;
        var reloading = MakeText(p, "Reloading...", new Vector2(300, -340), 22, TextAnchor.MiddleCenter);
        ui.reloadingText = reloading; reloading.gameObject.SetActive(false);
        var announce = MakeText(p, "WAVE 1", new Vector2(300, -200), 40, TextAnchor.MiddleCenter);
        ui.announcementText = announce; announce.gameObject.SetActive(false);
        var sGo = new GameObject("BossHP"); sGo.transform.SetParent(p);
        var slider = sGo.AddComponent<Slider>();
        var srt = sGo.GetComponent<RectTransform>();
        srt.anchorMin = new Vector2(0.25f, 0.92f); srt.anchorMax = new Vector2(0.75f, 0.96f);
        srt.offsetMin = Vector2.zero; srt.offsetMax = Vector2.zero;
        ui.bossHPSlider = slider; sGo.SetActive(false);
        ui.gameOverPanel = MakePanel(p, "GAME OVER");
        ui.gameClearPanel = MakePanel(p, "GAME CLEAR!");
        ui.gameOverPanel.SetActive(false); ui.gameClearPanel.SetActive(false);
        var cross = MakeText(p, "+", new Vector2(0, 0), 24, TextAnchor.MiddleCenter);
        var crt = cross.GetComponent<RectTransform>();
        crt.anchorMin = new Vector2(0.5f, 0.5f); crt.anchorMax = new Vector2(0.5f, 0.5f);
        crt.anchoredPosition = Vector2.zero;
        ui.UpdateScore(0); ui.UpdateWave(1, false); ui.UpdateRemaining(0);
        ui.UpdateAmmo(25, 25); ui.UpdateGrenade(5, 5);
    }

    static GameObject MakePanel(Transform p, string title)
    {
        var g = new GameObject(title); g.transform.SetParent(p);
        var img = g.AddComponent<Image>(); img.color = new Color(0, 0, 0, 0.7f);
        var rt = g.GetComponent<RectTransform>();
        rt.anchorMin = Vector2.zero; rt.anchorMax = Vector2.one;
        rt.offsetMin = Vector2.zero; rt.offsetMax = Vector2.zero;
        MakeText(g.transform, title, new Vector2(300, -250), 48, TextAnchor.MiddleCenter);
        return g;
    }
}
#endif

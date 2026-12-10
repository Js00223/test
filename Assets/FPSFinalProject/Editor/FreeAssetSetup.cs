#if UNITY_EDITOR
using System.Collections.Generic;
using UnityEngine;
using UnityEditor;
using FPSFinal;

// [무료 에셋 연동] 에셋스토어에서 받은 무료 에셋을 자동 탐색/연결하는 에디터 도구.
// 순서: 1) 메뉴 2번으로 가이드 확인 -> 스토어에서 무료 에셋 다운로드/Import
//       2) 메뉴 1번으로 씬 셋업 -> 3) 메뉴 3번으로 에셋 자동 연결
// 에셋이 하나도 없어도 1번 셋업만으로 기본 3D 모델로 실행된다 (폴백 보장).
public static class FreeAssetSetup
{
    const string Root = "Assets/FPSFinalProject";

    [MenuItem("FPS Final Project/2. Free Assets - Import Guide")]
    public static void ShowGuide()
    {
        EditorUtility.DisplayDialog("무료 에셋 가져오기 (전부 $0)",
            "아래 에셋을 에셋스토어에서 'Add to My Assets' 후\n" +
            "Window > Package Manager > My Assets 에서 Download/Import 하세요.\n" +
            "정확한 링크는 패키지 안 FREE_ASSETS.md 와 README에 있습니다.\n\n" +
            "필수 추천 (연출이 확 달라짐)\n" +
            "1) GLASSOFCOINS - Low Poly FPS pack (총기/손/수류탄)\n" +
            "2) War FX (총구 섬광/폭발)\n" +
            "3) Sci-Fi Styled Modular Pack (맵 장식 153종)\n" +
            "4) Free Sound Effects Pack Starter (사격/폭발음)\n" +
            "5) AllSky Free (하늘 Skybox 10종)\n\n" +
            "선택 추천\n" +
            "6) Cartoon FX Remaster Free (피격 이펙트)\n" +
            "7) Zombie 2 LowPoly Character (적 모델/애니메이션)\n" +
            "8) Weapons Pack - Free (수류탄/폭발물 모델)\n" +
            "9) DOTween (UI/반동 트윈) / Effect textures and prefabs\n\n" +
            "다 받은 뒤 메뉴 3번(Auto-Link)을 실행하면 자동 연결됩니다.\n" +
            "주의: Starter Assets-FirstPerson은 2022.3에서 URP 전용이라\n" +
            "Built-in인 본 프로젝트에는 넣지 마세요 (참고용으로만 표기).", "OK");
    }

    [MenuItem("FPS Final Project/3. Auto-Link Free Assets")]
    public static void AutoLink()
    {
        var report = new List<string>();
        var bridge = Object.FindObjectOfType<FreeAssetBridge>();
        if (bridge == null)
        {
            var go = new GameObject("FreeAssetBridge");
            bridge = go.AddComponent<FreeAssetBridge>();
            report.Add("FreeAssetBridge 오브젝트를 새로 만들었습니다.");
        }
        LinkVFX(bridge, report);
        LinkWeapon(bridge, report);
        LinkEnemyVisual(bridge, report);
        LinkDecor(bridge, report);
        LinkSkybox(report);
        LinkAudio(report);
        EditorUtility.SetDirty(bridge);
        Debug.Log("[FreeAssets] Auto-Link 결과\n" + string.Join("\n", report));
        EditorUtility.DisplayDialog("Free Assets Auto-Link",
            string.Join("\n", report) +
            "\n\n연결 안 된 항목은 기본 모델/이펙트로 동작합니다.\n" +
            "씬을 저장(Ctrl+S)하세요.", "OK");
    }

    // ---- 탐색 헬퍼: 이름 일부가 포함된 에셋을 찾는다 (폴더 구조가 달라도 동작) ----
    static string FindAsset(string typeFilter, params string[] nameHints)
    {
        var guids = AssetDatabase.FindAssets(typeFilter);
        foreach (var hint in nameHints)
            foreach (var g in guids)
            {
                var p = AssetDatabase.GUIDToAssetPath(g);
                if (p.ToLower().Contains(hint.ToLower())) return p;
            }
        return null;
    }
    static GameObject LoadPrefab(string path)
        => path == null ? null : AssetDatabase.LoadAssetAtPath<GameObject>(path);

    static void LinkVFX(FreeAssetBridge bridge, List<string> report)
    {
        // War FX: 총구 섬광/폭발 프리팹 (CFX/War FX 계열 이름 탐색)
        if (bridge.muzzleFlashPrefab == null)
        {
            bridge.muzzleFlashPrefab = LoadPrefab(FindAsset("t:Prefab",
                "CFXMuzzle", "MuzzleFlash", "WarFX_Muzzle", "Muzzle"));
            report.Add(bridge.muzzleFlashPrefab ? "OK  War FX 총구 섬광 연결" : "-   War FX 총구 섬광 없음 (기본 Light 섬광 사용)");
        }
        if (bridge.explosionPrefab == null)
        {
            bridge.explosionPrefab = LoadPrefab(FindAsset("t:Prefab",
                "CFX_Explosion", "ExplosionFire", "WarFX_Explosion", "Explosion"));
            report.Add(bridge.explosionPrefab ? "OK  War FX 폭발 이펙트 연결" : "-   War FX 폭발 없음 (기본 구체 폭발 사용)");
            if (bridge.explosionPrefab != null)
            {
                // 무기와 수류탄에도 같은 폭발/섬광을 쓰도록 기본값 주입
                var wc = Object.FindObjectOfType<WeaponController>();
                if (wc != null && wc.impactEffectPrefab == null)
                    wc.impactEffectPrefab = bridge.explosionPrefab;
            }
        }
        // Cartoon FX Remaster Free: 피격 이펙트
        if (bridge.hitEffectPrefab == null)
        {
            bridge.hitEffectPrefab = LoadPrefab(FindAsset("t:Prefab",
                "CFXR Hit", "CFXR_Hit", "Hit_A", "CartoonFX_Hit"));
            if (bridge.hitEffectPrefab != null)
            {
                var wc = Object.FindObjectOfType<WeaponController>();
                if (wc != null) wc.impactEffectPrefab = bridge.hitEffectPrefab;
                report.Add("OK  Cartoon FX 피격 이펙트 연결");
            }
            else report.Add("-   Cartoon FX 피격 이펙트 없음 (기본 스파크 사용)");
        }
    }

    static void LinkWeapon(FreeAssetBridge bridge, List<string> report)
    {
        // GLASSOFCOINS: FPS용 총기 프리팹 탐색 (ar1 등)
        if (bridge.storeWeaponViewModel == null)
        {
            bridge.storeWeaponViewModel = LoadPrefab(FindAsset("t:Prefab",
                "ar1", "ar2", "GlassOfCoins", "LowPolyFPS"));
            report.Add(bridge.storeWeaponViewModel
                ? "OK  Low Poly FPS Pack 총기 발견 (메뉴 4번으로 뷰모델 교체)"
                : "-   Low Poly FPS Pack 총기 없음 (기본 조립 총기 사용)");
        }
    }

    static void LinkEnemyVisual(FreeAssetBridge bridge, List<string> report)
    {
        if (bridge.enemyVisualPrefab == null)
        {
            bridge.enemyVisualPrefab = LoadPrefab(FindAsset("t:Prefab",
                "Zombie2", "Zombie_2", "Zombie"));
            report.Add(bridge.enemyVisualPrefab
                ? "OK  Zombie 적 모델 발견 (스폰 시 자동 부착 + Animator 구동)"
                : "-   Zombie 모델 없음 (기본 복합 3D 모델 사용)");
        }
    }

    static void LinkDecor(FreeAssetBridge bridge, List<string> report)
    {
        // Sci-Fi Styled Modular Pack: 장식 프리팹 몇 개를 모아 둔다
        var found = new List<GameObject>();
        string[] hints = { "SciFi", "Sci-Fi", "karboosx", "ModularPack" };
        foreach (var g in AssetDatabase.FindAssets("t:Prefab"))
        {
            var p = AssetDatabase.GUIDToAssetPath(g);
            foreach (var h in hints)
                if (p.ToLower().Contains(h.ToLower()))
                { var pf = LoadPrefab(p); if (pf) found.Add(pf); break; }
            if (found.Count >= 12) break;
        }
        if (found.Count > 0)
        {
            bridge.decorPrefabs = found.ToArray();
            report.Add($"OK  Sci-Fi Modular 장식 프리팹 {found.Count}개 연결 (메뉴 4번으로 맵 배치)");
        }
        else report.Add("-   Sci-Fi Modular Pack 없음 (기본 맵 구조 사용)");
    }

    static void LinkSkybox(List<string> report)
    {
        // AllSky Free: Skybox 머티리얼 탐색 후 적용
        var path = FindAsset("t:Material", "AllSky", "Skybox");
        if (path != null)
        {
            var mat = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (mat != null && (mat.shader.name.Contains("Skybox")))
            { RenderSettings.skybox = mat; report.Add("OK  AllSky Free Skybox 적용"); return; }
        }
        report.Add("-   AllSky Free Skybox 없음 (기본 Procedural 하늘 사용)");
    }

    static void LinkAudio(List<string> report)
    {
        var am = Object.FindObjectOfType<AudioManager>();
        if (am == null)
        {
            var go = new GameObject("AudioManager");
            am = go.AddComponent<AudioManager>();
        }
        AudioClip FindClip(params string[] hints)
            => AssetDatabase.LoadAssetAtPath<AudioClip>(FindAsset("t:AudioClip", hints));
        if (am.shootClip == null) am.shootClip = FindClip("gunshot", "gun_shot", "shoot", "rifle_shot");
        if (am.explosionClip == null) am.explosionClip = FindClip("explosion", "boom");
        if (am.reloadStartClip == null) am.reloadStartClip = FindClip("reload", "magazine");
        if (am.emptyClickClip == null) am.emptyClickClip = FindClip("empty", "click", "dry");
        if (am.hitClip == null) am.hitClip = FindClip("hit", "impact");
        int linked = 0;
        foreach (var c in new[] { am.shootClip, am.explosionClip, am.reloadStartClip, am.hitClip })
            if (c != null) linked++;
        EditorUtility.SetDirty(am);
        report.Add(linked > 0
            ? $"OK  사운드 클립 {linked}개 자동 연결 (나머지는 Inspector에서 지정 가능)"
            : "-   사운드 클립 없음 (무음으로 동작, Free SFX Pack 임포트 후 재실행)");
    }

    [MenuItem("FPS Final Project/4. Apply Store Models (Weapon/Decor)")]
    public static void ApplyStoreModels()
    {
        var bridge = Object.FindObjectOfType<FreeAssetBridge>();
        if (bridge == null) { EditorUtility.DisplayDialog("Free Assets", "먼저 메뉴 3번(Auto-Link)을 실행하세요.", "OK"); return; }
        int done = 0;
        // 1) 총기 뷰모델 교체: 카메라 자식 Weapon에 상점 총기를 붙이고 기본 총은 숨김
        var cam = Camera.main;
        if (cam != null && bridge.storeWeaponViewModel != null)
        {
            var weapon = cam.transform.Find("Weapon");
            if (weapon != null)
            {
                foreach (Transform ch in weapon) ch.gameObject.SetActive(false);
                var vm = (GameObject)PrefabUtility.InstantiatePrefab(bridge.storeWeaponViewModel, weapon);
                vm.transform.localPosition = new Vector3(0.25f, -0.22f, 0.45f);
                vm.transform.localRotation = Quaternion.identity;
                vm.transform.localScale = Vector3.one * 0.6f;
                // Muzzle 위치를 총구 끝으로 재지정
                var muzzle = weapon.Find("Muzzle");
                if (muzzle != null) muzzle.localPosition = new Vector3(0.25f, -0.18f, 1.0f);
                done++;
            }
        }
        // 2) 맵 장식: 두 맵의 빈 공간에 Sci-Fi 모듈러 프리팹을 엄폐물로 배치
        if (bridge.decorPrefabs != null && bridge.decorPrefabs.Length > 0)
        {
            foreach (var mapName in new[] { "MapA_Arena", "MapB_Maze" })
            {
                var map = GameObject.Find(mapName);
                if (map == null) continue;
                var decorRoot = new GameObject("StoreDecor_SciFi");
                decorRoot.transform.SetParent(map.transform);
                Vector3[] spots = { new Vector3(-14, 0, -12), new Vector3(14, 0, 2),
                    new Vector3(-3, 0, 16), new Vector3(16, 0, 16) };
                for (int i = 0; i < spots.Length; i++)
                {
                    var pf = bridge.decorPrefabs[i % bridge.decorPrefabs.Length];
                    var inst = (GameObject)PrefabUtility.InstantiatePrefab(pf, decorRoot.transform);
                    inst.transform.position = spots[i];
                    inst.transform.rotation = Quaternion.Euler(0, i * 90f, 0);
                }
                done++;
            }
        }
        EditorUtility.DisplayDialog("Free Assets",
            done > 0 ? $"적용 완료 ({done}건). Play로 확인하고 씬을 저장하세요."
                     : "적용할 상점 모델이 없습니다. 메뉴 2번 가이드를 확인하세요.", "OK");
    }
}
#endif

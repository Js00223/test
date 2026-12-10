using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace FPSFinal.EditorTools
{
    // [번들 에셋] 이 패키지에 직접 포함된 자체 제작 에셋(모델/텍스처/사운드/프리팹)을
    // 현재 열린 씬의 매니저들에 자동 연결한다.
    // 메뉴: FPS Final Project > 5. Link Bundled Assets (Models/Textures/Sounds)
    public static class BundledAssetsSetup
    {
        const string Root = "Assets/FPSFinalProject";

        static T Load<T>(string path) where T : Object
        {
            var obj = AssetDatabase.LoadAssetAtPath<T>(path);
            if (obj == null) Debug.LogWarning($"[BundledAssets] 못 찾음: {path}");
            return obj;
        }

        [MenuItem("FPS Final Project/5. Link Bundled Assets (Models/Textures/Sounds)")]
        public static void LinkBundledAssets()
        {
            int linked = 0;

            // 1) 사운드: 번들 WAV 9종 -> AudioManager
            var am = Object.FindObjectOfType<AudioManager>();
            if (am != null)
            {
                am.shootClip = Load<AudioClip>($"{Root}/Audio/SFX_Shoot.wav");
                am.emptyClickClip = Load<AudioClip>($"{Root}/Audio/SFX_EmptyClick.wav");
                am.reloadStartClip = Load<AudioClip>($"{Root}/Audio/SFX_Reload.wav");
                am.reloadEndClip = Load<AudioClip>($"{Root}/Audio/SFX_Reload.wav");
                am.explosionClip = Load<AudioClip>($"{Root}/Audio/SFX_Explosion.wav");
                am.hitClip = Load<AudioClip>($"{Root}/Audio/SFX_Hit.wav");
                am.enemyDieClip = Load<AudioClip>($"{Root}/Audio/SFX_EnemyDie.wav");
                am.playerHurtClip = Load<AudioClip>($"{Root}/Audio/SFX_Hit.wav");
                am.waveClearClip = Load<AudioClip>($"{Root}/Audio/SFX_WaveClear.wav");
                am.bossWarningClip = Load<AudioClip>($"{Root}/Audio/SFX_BossWarning.wav");
                am.gameClearClip = Load<AudioClip>($"{Root}/Audio/SFX_WaveClear.wav");
                am.gameOverClip = Load<AudioClip>($"{Root}/Audio/SFX_GameOver.wav");
                EditorUtility.SetDirty(am);
                linked++;
                Debug.Log("[BundledAssets] AudioManager에 번들 사운드 9종 연결 완료");
            }

            // 2) 프리팹: 번들 Enemy/Boss -> WaveManager, Grenade -> WeaponController
            var wm = Object.FindObjectOfType<WaveManager>();
            if (wm != null)
            {
                wm.enemyPrefab = Load<GameObject>($"{Root}/Prefabs/Enemy.prefab");
                wm.bossPrefab = Load<GameObject>($"{Root}/Prefabs/Boss.prefab");
                EditorUtility.SetDirty(wm);
                linked++;
                Debug.Log("[BundledAssets] WaveManager에 번들 Enemy/Boss 프리팹 연결 완료");
            }
            var wc = Object.FindObjectOfType<WeaponController>();
            if (wc != null)
            {
                wc.grenadePrefab = Load<GameObject>($"{Root}/Prefabs/Grenade.prefab");
                EditorUtility.SetDirty(wc);
                linked++;
                Debug.Log("[BundledAssets] WeaponController에 번들 Grenade 프리팹 연결 완료");
            }

            // 3) 머티리얼: 이름 규칙으로 맵 오브젝트에 번들 텍스처 머티리얼 적용
            var asphalt = Load<Material>($"{Root}/Materials/Mat_AsphaltGround.mat");
            var metalFloor = Load<Material>($"{Root}/Materials/Mat_MetalFloor.mat");
            var concrete = Load<Material>($"{Root}/Materials/Mat_ConcreteWall.mat");
            var wood = Load<Material>($"{Root}/Materials/Mat_WoodCrate.mat");
            var rust = Load<Material>($"{Root}/Materials/Mat_BarrelRust.mat");
            int mats = 0;
            foreach (var r in Object.FindObjectsOfType<MeshRenderer>())
            {
                string n = r.gameObject.name.ToLower();
                Material target = null;
                if (n.Contains("ground")) target = n.Contains("_b") ? metalFloor : asphalt;
                else if (n.Contains("wall")) target = concrete;
                else if (n.Contains("platform") || n.Contains("ramp")) target = metalFloor;
                else if (n.Contains("crate")) target = wood;
                else if (n.Contains("barrel")) target = rust;
                if (target != null) { r.sharedMaterial = target; EditorUtility.SetDirty(r); mats++; }
            }
            Debug.Log($"[BundledAssets] 맵 오브젝트 {mats}개에 번들 머티리얼 적용");

            EditorSceneManager.MarkSceneDirty(EditorSceneManager.GetActiveScene());
            Debug.Log($"[BundledAssets] 완료: 매니저 {linked}개 연결. 씬을 저장(Ctrl+S)하세요.");
            EditorUtility.DisplayDialog("Bundled Assets",
                $"번들 에셋 연결 완료\n- AudioManager/WaveManager/WeaponController: {linked}개\n- 맵 머티리얼 적용: {mats}개\n씬을 저장하세요.",
                "확인");
        }
    }
}

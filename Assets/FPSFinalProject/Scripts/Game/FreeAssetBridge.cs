using UnityEngine;

namespace FPSFinal
{
    // [무료 에셋 연동] 에셋스토어 무료 에셋의 프리팹/머티리얼을 한 곳에 모아 두는 다리.
    // 에디터 메뉴 "3. Auto-Link Free Assets"가 다운로드된 에셋을 자동 탐색해
    // 아래 필드에 연결한다. 비어 있는 항목은 기존 기본(Primitive) 방식으로 폴백한다.
    //
    // 연동 에셋 (전부 무료, README/FREE_ASSETS.md에 링크 정리):
    //  - GLASSOFCOINS Low Poly FPS Pack : 총기 뷰모델 + 애니메이션
    //  - War FX (Jean Moreno)           : 총구 섬광/폭발 파티클
    //  - Cartoon FX Remaster Free       : 피격/폭발 스타일라이즈드 이펙트
    //  - Sci-Fi Styled Modular Pack     : 맵 장식 프리팹
    //  - Zombie 2 LowPoly Character     : 적 모델/애니메이션 (Enemy가 Animator 구동)
    //  - AllSky Free                     : Skybox 머티리얼
    public class FreeAssetBridge : MonoBehaviour
    {
        public static FreeAssetBridge Instance { get; private set; }

        [Header("Weapons - GLASSOFCOINS Low Poly FPS Pack")]
        public GameObject storeWeaponViewModel; // 총기+손 뷰모델 프리팹
        public RuntimeAnimatorController storeWeaponAnimator;

        [Header("VFX - War FX / Cartoon FX Remaster Free")]
        public GameObject muzzleFlashPrefab;    // War FX 총구 섬광
        public GameObject explosionPrefab;      // War FX 폭발
        public GameObject hitEffectPrefab;      // Cartoon FX 피격
        public GameObject spawnEffectPrefab;    // 스폰 등장 이펙트 (선택)

        [Header("Enemy Visual - Zombie 2 LowPoly (선택)")]
        public GameObject enemyVisualPrefab;    // Enemy 루트 자식으로 붙는 모델
        public GameObject bossVisualPrefab;

        [Header("Environment - Sci-Fi Styled Modular Pack (선택)")]
        public GameObject[] decorPrefabs;       // 맵 장식용 모듈러 프리팹

        void Awake()
        {
            if (Instance != null && Instance != this) { Destroy(gameObject); return; }
            Instance = this;
        }

        public static void SpawnFX(GameObject prefab, Vector3 pos, Quaternion rot, float life = 2f)
        {
            if (prefab == null) return;
            var fx = Instantiate(prefab, pos, rot);
            Destroy(fx, life);
        }

        // 적 프리팹에 상점 모델을 자식으로 붙인다 (콜라이더/물리는 루트 유지)
        public static void AttachVisual(GameObject enemyRoot, GameObject visualPrefab, float scale = 1f)
        {
            if (enemyRoot == null || visualPrefab == null) return;
            // 기본 Primitive 몸통/머리 등은 숨기고 상점 모델로 교체
            foreach (Transform child in enemyRoot.transform)
            {
                var r = child.GetComponent<Renderer>();
                if (r != null) r.enabled = false;
            }
            var visual = Instantiate(visualPrefab, enemyRoot.transform);
            visual.transform.localPosition = Vector3.zero;
            visual.transform.localRotation = Quaternion.identity;
            visual.transform.localScale = Vector3.one * scale;
            foreach (var c in visual.GetComponentsInChildren<Collider>(true))
                c.enabled = false; // 충돌은 루트 CapsuleCollider가 담당
        }
    }
}

using System.Collections;
using UnityEngine;

namespace FPSFinal
{
    // [요구사항] 연발(5) + 탄창 25발/재장전(10) + 수류탄 5개(5)
    // [3D 전용] 사격은 Perspective 카메라 중심에서 쏘는 Physics.Raycast(3D 광선),
    // 총구 섬광 + 궤적(LineRenderer)은 3D 공간 좌표로 표시된다.
    public class WeaponController : MonoBehaviour
    {
        [Header("Shooting - Auto Fire (3D Raycast)")]
        public Camera fpsCamera;
        public Transform muzzlePoint;        // 총구 위치 (3D)
        public float fireRate = 0.12f;
        public int damage = 25;
        public float range = 100f;
        public GameObject impactEffectPrefab;

        [Header("Ammo - Magazine 25")]
        public int magazineSize = 25;
        public int CurrentAmmo { get; private set; }
        public float reloadDelay = 1.5f;
        public bool IsReloading { get; private set; } = false;

        [Header("Grenade - Limit 5")]
        public GameObject grenadePrefab;
        public Transform grenadeThrowPoint;
        public int maxGrenades = 5;
        public int CurrentGrenades { get; private set; }
        public float throwForce = 18f;

        float nextFireTime = 0f;
        LineRenderer tracer;
        Light muzzleLight;
        float muzzleTimer = 0f;

        void Start()
        {
            CurrentAmmo = magazineSize;
            CurrentGrenades = maxGrenades;
            if (fpsCamera == null) fpsCamera = Camera.main;
            // 궤적 표시용 LineRenderer를 런타임에 생성 (씬 조립 없이도 동작)
            var tGo = new GameObject("BulletTracer");
            tGo.transform.SetParent(transform);
            tracer = tGo.AddComponent<LineRenderer>();
            tracer.positionCount = 2;
            tracer.startWidth = 0.02f; tracer.endWidth = 0.02f;
            tracer.material = new Material(Shader.Find("Sprites/Default"));
            tracer.startColor = Color.yellow; tracer.endColor = Color.yellow;
            tracer.enabled = false;
            UIManager.Instance?.UpdateAmmo(CurrentAmmo, magazineSize);
            UIManager.Instance?.UpdateGrenade(CurrentGrenades, maxGrenades);
        }

        void Update()
        {
            if (GameManager.Instance != null &&
                (GameManager.Instance.IsGameOver || GameManager.Instance.IsGameClear)) return;
            if (muzzleTimer > 0f)
            {
                muzzleTimer -= Time.deltaTime;
                if (muzzleTimer <= 0f && muzzleLight) muzzleLight.enabled = false;
            }
            if (IsReloading) return;
            if (Input.GetKeyDown(KeyCode.R) && CurrentAmmo < magazineSize)
            { StartCoroutine(Reload()); return; }
            // [연발] 단발 GetMouseButtonDown이 아니라 누르는 동안 연속 발사
            if (Input.GetMouseButton(0) && Time.time >= nextFireTime)
            {
                nextFireTime = Time.time + fireRate;
                Shoot();
            }
            if (Input.GetKeyDown(KeyCode.G) || Input.GetMouseButtonDown(1)) ThrowGrenade();
        }

        void Shoot()
        {
            if (CurrentAmmo <= 0)
            {
                AudioManager.Instance?.PlayEmptyClick();
                UIManager.Instance?.ShowReloadNoti(true);
                return;
            }
            CurrentAmmo--;
            AudioManager.Instance?.PlayShoot();
            UIManager.Instance?.UpdateAmmo(CurrentAmmo, magazineSize);
            if (CurrentAmmo <= 0) UIManager.Instance?.ShowReloadNoti(true);
            if (fpsCamera == null) return;

            Vector3 origin = fpsCamera.transform.position;
            Vector3 dir = fpsCamera.transform.forward;
            Vector3 end = origin + dir * range;
            // 총구 섬광 (3D Point Light를 총구 위치에 잠깐 켠다)
            if (muzzlePoint != null)
            {
                if (muzzleLight == null)
                {
                    muzzleLight = muzzlePoint.gameObject.AddComponent<Light>();
                    muzzleLight.type = LightType.Point;
                    muzzleLight.color = new Color(1f, 0.75f, 0.3f);
                    muzzleLight.intensity = 3f; muzzleLight.range = 4f;
                }
                muzzleLight.enabled = true; muzzleTimer = 0.05f;
                // [무료 에셋] War FX 총구 섬광 프리팹이 연결돼 있으면 함께 재생
                if (FreeAssetBridge.Instance != null)
                    FreeAssetBridge.SpawnFX(FreeAssetBridge.Instance.muzzleFlashPrefab,
                        muzzlePoint.position, muzzlePoint.rotation, 0.5f);
            }
            if (Physics.Raycast(origin, dir, out RaycastHit hit, range))
            {
                end = hit.point;
                var enemy = hit.collider.GetComponentInParent<Enemy>();
                if (enemy != null) { enemy.TakeDamage(damage); AudioManager.Instance?.PlayHit(); }
                // [무료 에셋] Cartoon FX/War FX 피격 이펙트 우선, 없으면 기본 스파크
                var fxPrefab = impactEffectPrefab != null ? impactEffectPrefab
                    : (FreeAssetBridge.Instance != null ? FreeAssetBridge.Instance.hitEffectPrefab : null);
                if (fxPrefab != null)
                {
                    var fx = Instantiate(fxPrefab, hit.point,
                        Quaternion.LookRotation(hit.normal));
                    Destroy(fx, 1f);
                }
                else
                {
                    // 이펙트 프리팹이 없어도 맞은 지점에 작은 3D 구체가 반짝인다
                    var spark = GameObject.CreatePrimitive(PrimitiveType.Sphere);
                    spark.transform.position = hit.point;
                    spark.transform.localScale = Vector3.one * 0.12f;
                    var col = spark.GetComponent<Collider>(); if (col) Destroy(col);
                    Destroy(spark, 0.08f);
                }
            }
            if (tracer != null && muzzlePoint != null)
                StartCoroutine(ShowTracer(muzzlePoint.position, end));
        }

        IEnumerator ShowTracer(Vector3 from, Vector3 to)
        {
            tracer.SetPosition(0, from); tracer.SetPosition(1, to);
            tracer.enabled = true;
            yield return new WaitForSeconds(0.03f);
            tracer.enabled = false;
        }

        IEnumerator Reload()
        {
            IsReloading = true;
            AudioManager.Instance?.PlayReloadStart();
            UIManager.Instance?.ShowReloadNoti(false);
            UIManager.Instance?.ShowReloading(true);
            yield return new WaitForSeconds(reloadDelay); // Reload delay 1.5초
            CurrentAmmo = magazineSize;
            IsReloading = false;
            AudioManager.Instance?.PlayReloadEnd();
            UIManager.Instance?.ShowReloading(false);
            UIManager.Instance?.UpdateAmmo(CurrentAmmo, magazineSize);
            Debug.Log("[Weapon] Reload complete");
        }

        void ThrowGrenade()
        {
            if (CurrentGrenades <= 0) { Debug.Log("[Grenade] No grenades left"); return; }
            if (grenadePrefab == null || fpsCamera == null) return;
            CurrentGrenades--;
            UIManager.Instance?.UpdateGrenade(CurrentGrenades, maxGrenades);
            Vector3 pos = grenadeThrowPoint ? grenadeThrowPoint.position
                : fpsCamera.transform.position + fpsCamera.transform.forward;
            var go = Instantiate(grenadePrefab, pos, fpsCamera.transform.rotation);
            var rb = go.GetComponent<Rigidbody>();
            // 3D 포물선 투척: 전방 + 위쪽 성분을 합친 VelocityChange
            if (rb) rb.AddForce(fpsCamera.transform.forward * throwForce
                + Vector3.up * 4f, ForceMode.VelocityChange);
        }
    }
}

using UnityEngine;

namespace FPSFinal
{
    // [3D 전용] 수류탄 — Sphere + Rigidbody(3D)로 날아가고,
    // 폭발은 Physics.OverlapSphere(3D 구 범위)로 판정한다.
    [RequireComponent(typeof(Rigidbody))]
    [RequireComponent(typeof(SphereCollider))]
    public class Grenade : MonoBehaviour
    {
        public float delay = 2f;
        public float radius = 5f;
        public int damage = 100;
        public GameObject explosionEffectPrefab;
        float timer; bool exploded;
        void Start() { timer = delay; }
        void Update() { timer -= Time.deltaTime; if (timer <= 0 && !exploded) Explode(); }
        void OnCollisionEnter(Collision c) { if (c.gameObject.CompareTag("Enemy") && !exploded) Explode(); }
        void Explode()
        {
            exploded = true;
            AudioManager.Instance?.PlayExplosion(transform.position);
            // [무료 에셋] War FX 폭발 프리팹이 연결돼 있으면 우선 사용
            var bridgeFx = FreeAssetBridge.Instance != null
                ? FreeAssetBridge.Instance.explosionPrefab : null;
            var fxToUse = explosionEffectPrefab != null ? explosionEffectPrefab : bridgeFx;
            if (fxToUse)
            {
                var fx = Instantiate(fxToUse, transform.position, Quaternion.identity);
                Destroy(fx, 2f);
            }
            else
            {
                // 이펙트 프리팹이 없을 때: 커지는 반투명 구체 + 점광원으로 폭발 표시
                var boom = GameObject.CreatePrimitive(PrimitiveType.Sphere);
                boom.transform.position = transform.position;
                boom.transform.localScale = Vector3.one * radius;
                var col = boom.GetComponent<Collider>(); if (col) Destroy(col);
                var rend = boom.GetComponent<Renderer>();
                if (rend) rend.material.color = new Color(1f, 0.5f, 0.1f);
                var li = boom.AddComponent<Light>();
                li.type = LightType.Point; li.intensity = 4f; li.range = radius * 2f;
                li.color = new Color(1f, 0.6f, 0.2f);
                Destroy(boom, 0.25f);
            }
            foreach (var col in Physics.OverlapSphere(transform.position, radius))
            {
                var e = col.GetComponentInParent<Enemy>();
                if (e) e.TakeDamage(damage);
            }
            Destroy(gameObject);
        }
    }
}

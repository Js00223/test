using System.Collections;
using UnityEngine;

namespace FPSFinal
{
    // [3D 전용] Enemy — 3D 물리(Rigidbody + CapsuleCollider)로 추격한다.
    // 이동/회전/충돌/중력 모두 3D Physics 기준이며, 제거 시 점수가 증가한다.
    [RequireComponent(typeof(Rigidbody))]
    [RequireComponent(typeof(CapsuleCollider))]
    public class Enemy : MonoBehaviour
    {
        public int maxHealth = 100;
        public int scoreValue = 100;
        public float moveSpeed = 3f;
        public int attackDamage = 10;
        public float attackRange = 1.8f;
        public float attackCooldown = 1f;
        public float rotationSpeed = 8f;
        protected int currentHealth;
        protected Transform player;
        protected Rigidbody rb;
        float nextAttack;
        Renderer[] bodyRenderers;
        Color[] originalColors;
        Animator animator; // [무료 에셋] Zombie 등 상점 모델이 붙으면 자동 구동

        protected virtual void Start()
        {
            currentHealth = maxHealth;
            // [무료 에셋] Zombie 모델이 연결돼 있으면 기본 몸통 대신 부착
            if (FreeAssetBridge.Instance != null && FreeAssetBridge.Instance.enemyVisualPrefab != null
                && GetComponentInChildren<Animator>() == null)
                FreeAssetBridge.AttachVisual(gameObject, FreeAssetBridge.Instance.enemyVisualPrefab);
            animator = GetComponentInChildren<Animator>();
            rb = GetComponent<Rigidbody>();
            rb.useGravity = true;
            rb.constraints = RigidbodyConstraints.FreezeRotation;
            rb.interpolation = RigidbodyInterpolation.Interpolate;
            bodyRenderers = GetComponentsInChildren<Renderer>();
            originalColors = new Color[bodyRenderers.Length];
            for (int i = 0; i < bodyRenderers.Length; i++)
                originalColors[i] = bodyRenderers[i].material.color;
            var p = GameObject.FindGameObjectWithTag("Player");
            if (p) player = p.transform;
        }

        // 3D 물리 이동은 FixedUpdate에서 Rigidbody로 처리한다.
        protected virtual void FixedUpdate()
        {
            if (player == null || rb == null) return;
            float dist = Vector3.Distance(transform.position, player.position);
            if (animator != null) animator.SetFloat("Speed", dist > attackRange ? moveSpeed : 0f);
            if (dist > attackRange)
            {
                Vector3 dir = player.position - transform.position;
                dir.y = 0f;
                if (dir.sqrMagnitude < 0.0001f) return;
                dir.Normalize();
                rb.MovePosition(rb.position + dir * moveSpeed * Time.fixedDeltaTime);
                Quaternion look = Quaternion.LookRotation(dir, Vector3.up);
                rb.MoveRotation(Quaternion.Slerp(transform.rotation, look,
                    rotationSpeed * Time.fixedDeltaTime));
            }
            else if (Time.time >= nextAttack)
            {
                nextAttack = Time.time + attackCooldown;
                if (animator != null) animator.SetTrigger("Attack");
                player.GetComponent<PlayerHealth>()?.TakeDamage(attackDamage);
            }
        }

        protected virtual void Update() { }

        public virtual void TakeDamage(int damage)
        {
            currentHealth -= damage;
            Flash();
            if (currentHealth <= 0) Die();
        }

        protected void Flash()
        {
            if (isActiveAndEnabled) StartCoroutine(HitFlash());
        }

        IEnumerator HitFlash()
        {
            if (bodyRenderers == null) yield break;
            foreach (var r in bodyRenderers) if (r) r.material.color = Color.white;
            yield return new WaitForSeconds(0.06f);
            for (int i = 0; i < bodyRenderers.Length; i++)
                if (bodyRenderers[i]) bodyRenderers[i].material.color = originalColors[i];
        }

        protected virtual void Die()
        {
            if (animator != null) animator.SetTrigger("Die");
            AudioManager.Instance?.PlayEnemyDie();
            GameManager.Instance?.AddScore(scoreValue);
            WaveManager.Instance?.OnEnemyKilled(this);
            Destroy(gameObject);
        }
        public int CurrentHealth => currentHealth;
    }
}

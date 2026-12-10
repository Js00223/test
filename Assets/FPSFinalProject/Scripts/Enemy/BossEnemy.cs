using UnityEngine;

namespace FPSFinal
{
    // Wave3 완료 후 등장하는 3D Boss (HP 500, 2배 크기, +alpha: 체력바)
    public class BossEnemy : Enemy
    {
        protected override void Start()
        {
            maxHealth = 500; scoreValue = 1000; moveSpeed = 2.2f; attackDamage = 25;
            base.Start();
            transform.localScale = Vector3.one * 1.7f;
            UIManager.Instance?.ShowBossHP(true, currentHealth, maxHealth);
        }
        public override void TakeDamage(int damage)
        {
            currentHealth -= damage;
            Flash();
            UIManager.Instance?.ShowBossHP(true, Mathf.Max(currentHealth, 0), maxHealth);
            if (currentHealth <= 0) Die();
        }
        protected override void Die()
        {
            AudioManager.Instance?.PlayEnemyDie();
            UIManager.Instance?.ShowBossHP(false, 0, maxHealth);
            GameManager.Instance?.AddScore(scoreValue);
            WaveManager.Instance?.OnBossKilled(this);
            Destroy(gameObject);
            GameManager.Instance?.GameClear();
        }
    }
}

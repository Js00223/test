using UnityEngine;

namespace FPSFinal
{
    public class PlayerHealth : MonoBehaviour
    {
        public int maxHealth = 100;
        public int CurrentHealth { get; private set; }
        void Start() { CurrentHealth = maxHealth; UIManager.Instance?.UpdatePlayerHP(CurrentHealth, maxHealth); }
        public void TakeDamage(int damage)
        {
            CurrentHealth -= damage;
            AudioManager.Instance?.PlayPlayerHurt();
            UIManager.Instance?.UpdatePlayerHP(CurrentHealth, maxHealth);
            if (CurrentHealth <= 0) { CurrentHealth = 0; GameManager.Instance?.GameOver(); }
        }
        public void Heal(int amount)
        {
            CurrentHealth = Mathf.Min(maxHealth, CurrentHealth + amount);
            UIManager.Instance?.UpdatePlayerHP(CurrentHealth, maxHealth);
        }
    }
}

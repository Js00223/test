using UnityEngine;
using UnityEngine.UI;

namespace FPSFinal
{
    // [요구사항] UI 표시 (20): Wave 상태, Enemy 잔여 수, 점수, Bullet 잔여 수
    // + 수류탄 수, Reload noti, Player HP, Boss HP (+alpha)
    public class UIManager : MonoBehaviour
    {
        public static UIManager Instance { get; private set; }
        [Header("Required UI")]
        public Text waveText;            // Wave 상태
        public Text enemiesRemainingText; // Enemy 잔여 수
        public Text scoreText;           // 점수
        public Text ammoText;            // Bullet 잔여 수 (예: 25 / 25)
        [Header("Extra UI")]
        public Text grenadeText;
        public Text playerHPText;
        public GameObject reloadNotiObject;   // "Press R to Reload!"
        public Text reloadingText;
        public Text announcementText;
        public Slider bossHPSlider;
        public GameObject gameOverPanel;
        public GameObject gameClearPanel;
        public Text gameOverScoreText;
        public Text gameClearScoreText;

        void Awake() { Instance = this; if (reloadNotiObject) reloadNotiObject.SetActive(false); if (gameOverPanel) gameOverPanel.SetActive(false); if (gameClearPanel) gameClearPanel.SetActive(false); if (bossHPSlider) bossHPSlider.gameObject.SetActive(false); }
        public void UpdateWave(int wave, bool isBoss) { if (waveText) waveText.text = isBoss ? "Wave: BOSS" : $"Wave: {wave} / 3"; }
        public void UpdateRemaining(int n) { if (enemiesRemainingText) enemiesRemainingText.text = $"Enemies: {n}"; }
        public void UpdateScore(int s) { if (scoreText) scoreText.text = $"Score: {s}"; }
        public void UpdateAmmo(int cur, int max) { if (ammoText) ammoText.text = $"Bullet: {cur} / {max}"; }
        public void UpdateGrenade(int cur, int max) { if (grenadeText) grenadeText.text = $"Grenade: {cur} / {max}  (G)"; }
        public void UpdatePlayerHP(int cur, int max) { if (playerHPText) playerHPText.text = $"HP: {cur} / {max}"; }
        public void ShowReloadNoti(bool show) { if (reloadNotiObject) reloadNotiObject.SetActive(show); }
        public void ShowReloading(bool show) { if (reloadingText) reloadingText.gameObject.SetActive(show); }
        public void ShowBossHP(bool show, int cur, int max) { if (!bossHPSlider) return; bossHPSlider.gameObject.SetActive(show); if (show) { bossHPSlider.maxValue = max; bossHPSlider.value = cur; } }
        public void ShowWaveAnnouncement(string msg) { if (!announcementText) return; announcementText.text = msg; announcementText.gameObject.SetActive(true); CancelInvoke(nameof(HideAnnouncement)); Invoke(nameof(HideAnnouncement), 2f); }
        void HideAnnouncement() { if (announcementText) announcementText.gameObject.SetActive(false); }
        public void ShowGameOver(int s) { if (gameOverPanel) gameOverPanel.SetActive(true); if (gameOverScoreText) gameOverScoreText.text = $"Final Score: {s}"; }
        public void ShowGameClear(int s) { if (gameClearPanel) gameClearPanel.SetActive(true); if (gameClearScoreText) gameClearScoreText.text = $"Final Score: {s}"; }
    }
}

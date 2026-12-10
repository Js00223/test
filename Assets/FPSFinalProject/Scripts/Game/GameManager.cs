using UnityEngine;

namespace FPSFinal
{
    // 전체 게임 상태, 점수, 맵 선택을 관리 (싱글톤)
    public enum MapType { MapA_Arena, MapB_Maze }

    public class GameManager : MonoBehaviour
    {
        public static GameManager Instance { get; private set; }
        public int Score { get; private set; } = 0;
        public bool IsGameOver { get; private set; } = false;
        public bool IsGameClear { get; private set; } = false;
        public MapType SelectedMap = MapType.MapA_Arena;

        void Awake()
        {
            if (Instance != null && Instance != this) { Destroy(gameObject); return; }
            Instance = this;
            Time.timeScale = 1f;
        }

        public void AddScore(int amount)
        {
            if (IsGameOver || IsGameClear) return;
            Score += amount;
            UIManager.Instance?.UpdateScore(Score);
            Debug.Log($"[Score] +{amount} => {Score}");
        }

        public void GameOver()
        {
            if (IsGameOver) return;
            IsGameOver = true;
            AudioManager.Instance?.PlayGameOver();
            Cursor.lockState = CursorLockMode.None; Cursor.visible = true;
            UIManager.Instance?.ShowGameOver(Score);
        }

        public void GameClear()
        {
            if (IsGameClear) return;
            IsGameClear = true;
            AudioManager.Instance?.PlayGameClear();
            Cursor.lockState = CursorLockMode.None; Cursor.visible = true;
            UIManager.Instance?.ShowGameClear(Score);
        }
    }
}

using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace FPSFinal
{
    // [요구사항] Wave 방식 (20) + Enemy Spawn Point (10)
    // Wave1:5, Wave2:8, Wave3:12 -> 처치할수록 동시 생성/난이도 증가 -> Boss
    public class WaveManager : MonoBehaviour
    {
        public static WaveManager Instance { get; private set; }
        public GameObject enemyPrefab;
        public GameObject bossPrefab;
        public float spawnInterval = 1.5f;
        public float waveIntermission = 3f;
        public int[] waveEnemyCounts = new int[] { 5, 8, 12 };

        public int CurrentWave { get; private set; } = 0; // 1~3, 4=Boss
        public int RemainingEnemies { get; private set; } = 0;
        public bool IsBossPhase { get; private set; } = false;
        List<Enemy> alive = new List<Enemy>();
        int toSpawn = 0;

        void Awake() { Instance = this; }
        void Start() { StartWaves(); }

        public void StartWaves()
        {
            StopAllCoroutines();
            foreach (var e in alive) if (e) Destroy(e.gameObject);
            alive.Clear(); CurrentWave = 0; IsBossPhase = false;
            StartCoroutine(WaveRoutine());
        }

        IEnumerator WaveRoutine()
        {
            for (int w = 0; w < waveEnemyCounts.Length; w++)
            {
                CurrentWave = w + 1;
                toSpawn = waveEnemyCounts[w];
                RemainingEnemies = toSpawn;
                UIManager.Instance?.UpdateWave(CurrentWave, false);
                UIManager.Instance?.UpdateRemaining(RemainingEnemies);
                UIManager.Instance?.ShowWaveAnnouncement($"WAVE {CurrentWave}");
                yield return new WaitForSeconds(2f);
                yield return StartCoroutine(SpawnWave(toSpawn, w));
                yield return new WaitUntil(() => alive.Count == 0 && toSpawn == 0);
                if (w < waveEnemyCounts.Length - 1)
                {
                    AudioManager.Instance?.PlayWaveClear();
                    UIManager.Instance?.ShowWaveAnnouncement($"WAVE {CurrentWave} CLEAR!");
                    yield return new WaitForSeconds(waveIntermission);
                }
            }
            // Boss Phase
            CurrentWave = 4; IsBossPhase = true; RemainingEnemies = 1;
            AudioManager.Instance?.PlayBossWarning();
            UIManager.Instance?.UpdateWave(CurrentWave, true);
            UIManager.Instance?.UpdateRemaining(1);
            UIManager.Instance?.ShowWaveAnnouncement("WARNING: BOSS!");
            yield return new WaitForSeconds(2f);
            SpawnBoss();
        }

        IEnumerator SpawnWave(int count, int waveIndex)
        {
            var points = MapManager.Instance ? MapManager.Instance.GetCurrentSpawnPoints() : null;
            for (int i = 0; i < count; i++)
            {
                Transform sp = (points != null && points.Length > 0) ? points[i % points.Length] : transform;
                var go = Instantiate(enemyPrefab, sp.position, sp.rotation);
                var e = go.GetComponent<Enemy>();
                // Wave가 올라갈수록 체력/속도 증가 (생성 증가 + 난이도 증가)
                if (e != null) { e.maxHealth = 100 + waveIndex * 25; e.moveSpeed = 3f + waveIndex * 0.5f; }
                if (e != null) alive.Add(e);
                toSpawn--; // 실제 남은 총수는 alive+toSpawn 기준이나 UI는 아래에서 재계산
                RemainingEnemies = alive.Count + toSpawn;
                UIManager.Instance?.UpdateRemaining(RemainingEnemies);
                yield return new WaitForSeconds(spawnInterval);
            }
            RemainingEnemies = alive.Count;
            UIManager.Instance?.UpdateRemaining(RemainingEnemies);
        }

        void SpawnBoss()
        {
            var points = MapManager.Instance ? MapManager.Instance.GetCurrentSpawnPoints() : null;
            Transform sp = (points != null && points.Length > 0) ? points[0] : transform;
            var go = Instantiate(bossPrefab ? bossPrefab : enemyPrefab, sp.position, sp.rotation);
            if (!go.GetComponent<BossEnemy>())
            {
                // Boss 프리팹이 일반 Enemy면 Boss 컴포넌트로 교체
                var old = go.GetComponent<Enemy>(); if (old) Destroy(old);
                go.AddComponent<BossEnemy>();
            }
        }

        public void OnEnemyKilled(Enemy e)
        {
            alive.Remove(e);
            RemainingEnemies = alive.Count + Mathf.Max(toSpawn, 0);
            if (IsBossPhase) RemainingEnemies = alive.Count;
            UIManager.Instance?.UpdateRemaining(RemainingEnemies);
        }
        public void OnBossKilled(Enemy e) { RemainingEnemies = 0; UIManager.Instance?.UpdateRemaining(0); }
    }

    // Spawn Point 표시용 (Scene에서 초록 기즈모로 보임)
    public class SpawnPoint : MonoBehaviour
    {
        void OnDrawGizmos() { Gizmos.color = Color.green; Gizmos.DrawWireSphere(transform.position, 0.6f); Gizmos.DrawLine(transform.position, transform.position + transform.forward * 2f); }
    }
}

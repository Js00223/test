using UnityEngine;

namespace FPSFinal
{
    // [요구사항] Map 변경 (10점)
    // MapA(아레나)와 MapB(미로/도시)를 GameObject 그룹으로 분리하고
    // 시작 메뉴 또는 키 1/2로 전환한다. 맵마다 Player 스폰과 Enemy 스폰 포인트가 다르다.
    public class MapManager : MonoBehaviour
    {
        public static MapManager Instance { get; private set; }
        public GameObject mapA_Root;
        public GameObject mapB_Root;
        public Transform playerSpawnA;
        public Transform playerSpawnB;
        public Transform[] spawnPointsA;
        public Transform[] spawnPointsB;
        public MapType CurrentMap { get; private set; } = MapType.MapA_Arena;

        void Awake() { Instance = this; }

        void Update()
        {
            // 플레이 중에도 1/2 키로 맵 변경 가능 (Wave는 재시작됨)
            if (Input.GetKeyDown(KeyCode.Alpha1)) SelectMap(MapType.MapA_Arena, true);
            if (Input.GetKeyDown(KeyCode.Alpha2)) SelectMap(MapType.MapB_Maze, true);
        }

        public void SelectMap(MapType map, bool restartWave = false)
        {
            CurrentMap = map;
            if (GameManager.Instance != null) GameManager.Instance.SelectedMap = map;
            if (mapA_Root) mapA_Root.SetActive(map == MapType.MapA_Arena);
            if (mapB_Root) mapB_Root.SetActive(map == MapType.MapB_Maze);

            var player = GameObject.FindGameObjectWithTag("Player");
            if (player != null)
            {
                var spawn = map == MapType.MapA_Arena ? playerSpawnA : playerSpawnB;
                if (spawn != null)
                {
                    var cc = player.GetComponent<CharacterController>();
                    if (cc) cc.enabled = false;
                    player.transform.position = spawn.position;
                    player.transform.rotation = spawn.rotation;
                    if (cc) cc.enabled = true;
                }
            }
            Debug.Log($"[Map] Changed to {map}");
            if (restartWave && WaveManager.Instance != null) WaveManager.Instance.StartWaves();
        }

        public Transform[] GetCurrentSpawnPoints()
            => CurrentMap == MapType.MapA_Arena ? spawnPointsA : spawnPointsB;
    }
}

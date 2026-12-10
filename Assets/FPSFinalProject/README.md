# FPS Game 프로젝트 — 기말고사 평가용 개인 프로젝트 (완전 3D)

Unity (C#) / 권장 버전: Unity 2022.3 LTS
**이 프로젝트는 3D 전용입니다. 2D 템플릿으로 만들면 실행되지 않는 구조가 아니라,
모든 시스템이 3D API로 구현되어 있습니다.**

## 📦 이번 버전: 실제 에셋을 포함해 다시 Export (메가바이트 패키지)
이전 버전(26KB)은 스크립트+문서만 들어 있었습니다. 이번 버전은
**3D 모델(OBJ 7종), 텍스처(PNG 8종), 사운드(WAV 9종), 머티리얼 8종,
프리팹 6종, 완성 씬**을 패키지 안에 직접 넣어 다시 Export해서
메가바이트 단위 패키지가 됐습니다. 전부 이 프로젝트용으로 만든
자체 제작 에셋이라 Import만 하면 바로 보입니다. 목록은
`BUNDLED_ASSETS.md`를 보세요.

## ⚠️ 시작 전 필수: 프로젝트를 "3D"로 만드세요
1. Unity Hub > New Project > **3D (Built-in Render Pipeline)** 템플릿 선택
   (2D 템플릿 ❌ / 3D 템플릿 ⭕)
2. 프로젝트 이름/저장 위치 지정 후 Create

## 설치법 (3분)
1. 위에서 만든 **3D 프로젝트**를 연다
2. Assets > Import Package > Custom Package 로 이 `.unitypackage` 선택 → Import All
3. `Assets/FPSFinalProject/Scenes/MainScene.unity` 열고 ▶ Play
   - 맵 2개, 플레이어, 적/보스/수류탄 프리팹, 스폰 포인트, 번들 사운드가
     이미 연결된 완성 씬입니다.
   - HUD Canvas까지 포함한 전체 재생성을 원하면 상단 메뉴
     **FPS Final Project > 1. Setup Complete 3D Scene (One Click)** 클릭
   - 번들 에셋 연결만 다시 하고 싶으면 메뉴
     **5. Link Bundled Assets** 실행

## 무료 에셋 적극 연동 (에셋스토어, 전부 $0)
이 프로젝트는 기본 모델만으로도 실행되지만, **에셋스토어 무료 에셋을 받아
연결하면 연출이 크게 달라지도록** 설계되어 있습니다. 자세한 링크/표는
패키지 안 `FREE_ASSETS.md`를 보세요.

1. 메뉴 **2. Free Assets - Import Guide** 로 목록 확인
2. 에셋스토어에서 아래 에셋을 Add to My Assets → Package Manager에서 Import
   - GLASSOFCOINS Low Poly FPS Pack (총기/손/수류탄 모델+애니메이션)
   - War FX (총구 섬광/폭발), Cartoon FX Remaster Free (피격 이펙트)
   - Sci-Fi Styled Modular Pack (맵 장식 프리팹 153종)
   - Free Sound Effects Pack Starter (사격/폭발/재장전 사운드)
   - AllSky Free (Skybox), Zombie 2 LowPoly (적 모델/애니메이션)
   - Weapons Pack - Free (추가 무기 모델)
3. 메뉴 **3. Auto-Link Free Assets** → 받은 에셋을 자동 탐색해
   `FreeAssetBridge`/`AudioManager`에 연결 (하늘 Skybox도 자동 적용)
4. 메뉴 **4. Apply Store Models** → 총기 뷰모델 교체 + Sci-Fi 장식 맵 배치

> 라이선스 안내: 에셋스토어 EULA상 남의 에셋 원본 파일을 이 패키지에 넣어
> 재배포할 수 없어서, 에셋스토어 에셋은 **연결 코드
> (`FreeAssetBridge.cs`, `FreeAssetSetup.cs`, `AudioManager.cs`)**로
> 다운로드 후 연결하는 방식입니다. 패키지에 직접 들어 있는 모델/텍스처/
> 사운드는 전부 자체 제작 번들 에셋(`BUNDLED_ASSETS.md`)이라,
> 에셋스토어에서 아무것도 안 받아도 모델/사운드가 있는 상태로 실행됩니다.

## 3D인 근거 (발표/채점 설명용)
| 시스템 | 3D 구현 |
|---|---|
| 카메라 | Perspective Camera (Orthographic 아님), FOV 75°, 마우스 Y로 상하 조준 |
| 플레이어 이동 | `CharacterController` + `Vector3`, 중력·점프(Y축), 전후좌우 3D 이동 |
| 사격 | 카메라 중심 `Physics.Raycast` (3D 광선), 총구 섬광 Light + 3D 궤적 LineRenderer, 명중 지점 스파크 |
| 적 이동 | `Rigidbody.MovePosition/MoveRotation` + `CapsuleCollider`, 중력 적용, 벽·상자와 3D 충돌 |
| 적 모델 | 몸통(Capsule) + 머리(Sphere) + 눈 + 총(Cube)으로 조립한 복합 3D 프리팹 |
| 맵 | 두께 있는 지면 박스, 높이 3~4 벽, 고지대 플랫폼 + 경사 램프, 기둥(Cylinder), 상자(Cube), 드럼통(Cylinder), 그림자(Directional Light, Soft Shadows), Skybox + Fog |
| 수류탄 | `Rigidbody` 포물선 투척 (전방+위쪽), `Physics.OverlapSphere` 3D 구 범위 폭발 |
| 코드 전체 | `Rigidbody2D / Physics2D / SpriteRenderer` 사용 0건 — 전부 3D 컴포넌트 |

## 조작법
| 키 | 동작 |
|---|---|
| WASD / 마우스 | 이동 / 시점 (상하좌우) |
| 마우스 왼쪽 (꾹 누르기) | 연발 사격 |
| R | 재장전 (탄창 0일 때 Reload noti 표시 후) |
| G 또는 마우스 오른쪽 | 수류탄 투척 (5개 제한) |
| Shift / Space | 달리기 / 점프 |
| 1 / 2 | MapA / MapB 변경 |

## 필수 요구사항 구현표 (80점) — 채점 대응
| 항목 | 배점 | 구현 위치 |
|---|---|---|
| Map 변경 | 10 | `MapManager.cs`, `MapA_Arena`(개방형 아레나 + 중앙 고지대) / `MapB_Maze`(미로 + 구석 고지대). 플레이 중 1/2키 전환, 맵별 플레이어·적 스폰 분리 |
| Player 격발 단발→연발 | 5 | `WeaponController.cs` — `Input.GetMouseButton(0)` + `fireRate=0.12초` |
| 수류탄 무제한→5개 | 5 | `WeaponController.cs` — `maxGrenades=5`, 0이면 투척 불가, UI 표시 |
| 탄알 무제한→탄창 25발, Reload noti 후 R로 보충, Reload delay | 10 | `WeaponController.cs` — `magazineSize=25`, 0발 시 `ShowReloadNoti(true)`, R 입력 시 `reloadDelay=1.5초` 후 보충 |
| Enemy spawn point + 제거 시 점수 증가 | 10 | `WaveManager.cs`/`SpawnPoint`(맵당 5곳, 바닥 3D 원판 마커 + 기즈모), `Enemy.Die()` → `GameManager.AddScore(100)` (보스 1000) |
| Wave 운용 Wave1~3 + Boss | 20 | `WaveManager.cs` — Wave1:5, Wave2:8, Wave3:12 (웨이브마다 체력+25, 속도+0.5), Wave3 후 Boss(HP 500) 등장, 처치 시 Game Clear |
| UI 표시: Wave 상태, Enemy 잔여 수, 점수, Bullet 잔여 수 | 20 | `UIManager.cs` + Canvas — 4종 상시 표시 (+ 수류탄·HP 추가) |

## +alpha 추가 기능
- Boss 체력바, Wave 알림, Player HP와 Game Over/Clear 화면
- 달리기(Shift), 점프, 총구 섬광·탄 궤적·명중 스파크, 수류탄 폭발 이펙트
- 고지대 플랫폼/램프를 활용한 3D 공간 전투, 웨이브 난이도 상승
- 에디터 원클릭 3D 자동 셋업 도구 (`FPSProjectSetup.cs`)
- **에셋스토어 무료 에셋 파이프라인**: `FreeAssetBridge` + 자동 연결 에디터
  도구(`FreeAssetSetup`) + 사운드 매니저(`AudioManager`)로 총기 모델, 파티클,
  하늘, 사운드, 적 모델/애니메이션을 교체 가능. 에셋 출처는 `FREE_ASSETS.md`에 표기

## 폴더 구조
```
Assets/FPSFinalProject/
  Scripts/Player/PlayerController.cs, PlayerHealth.cs
  Scripts/Weapon/WeaponController.cs, Grenade.cs
  Scripts/Enemy/Enemy.cs, BossEnemy.cs
  Scripts/Game/GameManager.cs, WaveManager.cs, MapManager.cs
  Scripts/Game/AudioManager.cs, FreeAssetBridge.cs  (무료 에셋 연동)
  Scripts/UI/UIManager.cs
  Editor/FPSProjectSetup.cs, FreeAssetSetup.cs  (셋업 + 에셋 자동 연결)
  Editor/BundledAssetsSetup.cs  (번들 에셋 자동 연결, 메뉴 5번)
  FREE_ASSETS.md  (에셋스토어 무료 에셋 목록/링크/연결법)
  BUNDLED_ASSETS.md  (패키지에 직접 포함된 자체 제작 에셋 목록)
  Models/     OBJ 3D 모델 7종 (소총/적/보스/수류탄/상자/드럼통/바리케이드)
  Textures/   PNG 텍스처 8종 (1024×1024)
  Audio/      WAV 사운드 9종 (사격/폭발/재장전/피격 등)
  Materials/  텍스처가 연결된 머티리얼 8종
  Prefabs/    Enemy/Boss/Grenade/RifleViewModel/Crate/Barrel 6종
  Scenes/     MainScene.unity (전부 연결된 완성 씬)
```

## 수동 연결 (자동 셋업을 안 쓸 경우)
빈 3D 씬에 GameManager/MapManager/WaveManager/UIManager 오브젝트를 만들고,
적 프리팹 루트에 CapsuleCollider + Rigidbody + Enemy.cs를, 보스 프리팹에
BossEnemy.cs를 붙인 뒤 WaveManager에 프리팹을, MapManager에 맵 루트 2개와
스폰 포인트들을 Inspector에서 연결하세요.
카메라는 Perspective인지 꼭 확인하세요 (Inspector > Projection: Perspective).

## 발표/보고서 팁
- Hierarchy에서 적 프리팹을 펼쳐 몸통/머리/눈/총 자식 오브젝트를 보여주면 3D 모델임이 바로 드러납니다.
- MapA 중앙 플랫폼에 램프로 올라가 내려다보는 장면을 캡처하면 3D 공간감이 가장 잘 보입니다.
- 요구사항 표의 변수명(`magazineSize`, `reloadDelay`, `maxGrenades`, `waveEnemyCounts`)을 그대로 캡처하면 배점 근거로 제시하기 좋습니다.

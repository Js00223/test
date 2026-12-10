# 번들 에셋 목록 — 패키지에 직접 포함된 자체 제작 에셋

이전 버전은 스크립트+문서만 들어 있어 26KB였습니다. 이번 버전은
**실제 바이너리 에셋 파일을 패키지 안에 직접 포함**해서 다시 Export한
버전으로, 전체 크기가 메가바이트 단위입니다 (학교 견본과 같은 형태).

포함된 에셋은 전부 이 프로젝트를 위해 절차적으로 생성한 **자체 제작
오리지널 에셋**입니다. 그래서 과제 제출/공유에 그대로 포함할 수 있고,
별도 다운로드 없이 Import만으로 바로 보입니다.

## Models/ (OBJ 3D 모델 7종, 자체 제작)
| 파일 | 내용 |
|---|---|
| Model_Rifle.obj | 소총 (몸통/총열/탄창/개머리판/조준기 조립 모델) |
| Model_EnemySoldier.obj | 적 병사 (다리/몸통/방탄조끼/팔/머리/헬멧/소총, 약 1.8m) |
| Model_BossBrute.obj | 보스 (대형 몸통/흉갑/어깨갑주/중화기, 약 2.4m) |
| Model_Grenade.obj | 수류탄 (구형 몸체 + 안전핀/레버) |
| Model_Crate.obj | 상자 1m |
| Model_Barrel.obj | 드럼통 (원통 24각) |
| Model_Barricade.obj | 바리케이드 엄폐물 |

## Textures/ (PNG 1024×1024 텍스처 8종, 자체 제작)
Mat_ConcreteWall / Mat_MetalFloor / Mat_AsphaltGround / Mat_WoodCrate /
Mat_BarrelRust / Mat_CamoUniform / Mat_GunMetal / Mat_BossArmor
머티리얼이 `Materials/` 폴더에 연결된 상태로 들어 있습니다.

## Audio/ (WAV 사운드 9종, 자체 합성)
SFX_Shoot, SFX_Explosion, SFX_Reload, SFX_Hit, SFX_EmptyClick,
SFX_WaveClear, SFX_GameOver, SFX_BossWarning, SFX_EnemyDie
포함된 `MainScene`의 AudioManager에 이미 연결돼 있고, 메뉴 5번으로도
다시 연결할 수 있습니다.

## Prefabs/ (프리팹 6종)
Enemy (Model_EnemySoldier + Camo 머티리얼 + Enemy.cs),
Boss (Model_BossBrute + BossArmor 머티리얼 + BossEnemy.cs),
Grenade (Model_Grenade + Grenade.cs),
RifleViewModel (Model_Rifle + GunMetal 머티리얼),
Crate, Barrel

## Scenes/
MainScene.unity — 맵 2종, 플레이어+카메라+총기, 매니저 6종,
스폰 포인트, 번들 사운드/프리팹이 **이미 연결된 완성 씬**.
Import 후 바로 열고 Play 할 수 있습니다. HUD Canvas까지 포함한
전체 재생성은 메뉴 1번(Setup Complete 3D Scene)이 담당합니다.

## 에셋스토어 무료 에셋과의 관계
- 이 번들 에셋 덕분에 에셋스토어에서 **아무것도 안 받아도** 모델/텍스처/
  사운드가 있는 상태로 실행됩니다.
- 더 화려하게 만들고 싶으면 기존 방식 그대로 `FREE_ASSETS.md`의
  에셋스토어 무료 에셋을 받아 메뉴 3/4번으로 교체할 수 있습니다.
- 에셋스토어 에셋 원본 파일을 이 패키지에 넣어 재배포하는 것은
  에셋스토어 EULA가 금지하므로, 상점 에셋은 계속 "다운로드 후 연결"
  방식입니다. 번들 에셋은 자체 제작이라 패키지 포함이 가능합니다.

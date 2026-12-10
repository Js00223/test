# 무료 에셋 연동 가이드 — Unity Asset Store (전부 $0)

이 프로젝트는 에셋스토어 **무료 에셋을 적극 활용**하도록 설계되어 있습니다.
다만 에셋스토어 라이선스(EULA)상 남의 에셋 파일을 이 `.unitypackage` 안에
그대로 넣어 재배포할 수는 없습니다. 그래서 방식은 다음과 같습니다.

1. 아래 링크에서 각 에셋을 **Add to My Assets** (무료)
2. Unity에서 **Window > Package Manager > My Assets** 로 Download + Import
3. 상단 메뉴 **FPS Final Project > 3. Auto-Link Free Assets** 실행
   → 총기/이펙트/하늘/사운드/적 모델이 자동으로 찾아져 연결됩니다
4. 상단 메뉴 **FPS Final Project > 4. Apply Store Models** 실행
   → 총기 뷰모델 교체 + Sci-Fi 장식이 맵에 배치됩니다

에셋을 하나도 안 받아도 게임은 기본 3D 모델로 100% 실행됩니다.
받은 만큼만 연출이 교체되는 **폴백 구조**입니다.

## 적극 연동 에셋 (코드로 연결됨)

| # | 에셋 | 가격 | 이 프로젝트에서 하는 일 | 연결 위치 |
|---|---|---|---|---|
| 1 | GLASSOFCOINS - Low Poly FPS pack | 무료 | 총기+손 뷰모델, 소총/샷건/SMG, 수류탄 모델, 발사/재장전 애니메이션 | `FreeAssetBridge.storeWeaponViewModel`, 메뉴 4번 |
| 2 | War FX | 무료 | 총구 섬광, 폭발, 화염 파티클 40종+ | `WeaponController` 섬광, `Grenade` 폭발 |
| 3 | Sci-Fi Styled Modular Pack | 무료 | 맵 장식/엄폐물 프리팹 153종 (벽/기계/컴퓨터/홀로그램 등) | 메뉴 4번 맵 배치, `FreeAssetBridge.decorPrefabs` |
| 4 | Free Sound Effects Pack Starter - All categories | 무료 | 사격/재장전/폭발/피격/Wave 사운드 | `AudioManager` 전체 |
| 5 | AllSky Free - 10 Sky / Skybox Set | 무료 | 하늘 Skybox 10종으로 교체 | `RenderSettings.skybox` (메뉴 3번) |
| 6 | Cartoon FX Remaster Free | 무료 | 피격/명중 스타일라이즈드 이펙트 | `WeaponController.impactEffectPrefab` |
| 7 | Zombie 2 LOWPOLY CHARACTER | 무료 | 적 모델 교체 + Mecanim 애니메이션 (Speed/Attack/Die 파라미터를 `Enemy.cs`가 구동) | `FreeAssetBridge.enemyVisualPrefab` |
| 8 | Weapons Pack - Free | 무료 | 수류탄/폭발물 등 추가 무기 모델 풀 | 수류탄 프리팹 교체용 (Inspector 지정) |

## 에셋별 링크 (에셋스토어 원본)

1. GLASSOFCOINS - Low Poly FPS pack
   https://assetstore.unity.com/packages/3d/props/weapons/glassofcoins-low-poly-fps-pack-196540?aid=1011lGbg&pubref=am
2. War FX
   https://assetstore.unity.com/packages/vfx/particles/war-fx-5669?aid=1101lKWi
3. Sci-Fi Styled Modular Pack
   https://assetstore.unity.com/packages/3d/environments/sci-fi/sci-fi-styled-modular-pack-82913
4. Free Sound Effects Pack Starter - All categories
   https://assetstore.unity.com/packages/audio/sound-fx/free-sound-effects-pack-starter-all-categories-155776?aid=1101lKWi&pubref=155776
5. AllSky Free - 10 Sky / Skybox Set
   https://assetstore.unity.com/packages/2d/textures-materials/sky/allsky-free-10-sky-skybox-set-146014?aid=1101l8vAv
6. Cartoon FX Remaster Free
   https://assetstore.unity.com/packages/vfx/particles/cartoon-fx-remaster-free-109565?clickref=1011lywUkoMx&utm_source=partnerize&utm_medium=affiliate&utm_campaign=unity_affiliate
7. Zombie 2 | LOWPOLY CHARACTER
   https://assetstore.unity.com/packages/3d/characters/creatures/zombie-2-lowpoly-character-215137?aid=1011loDfK
8. Weapons Pack - Free
   https://assetstore.unity.com/packages/3d/props/weapons/weapons-pack-free-259025?aid=1011l37no&pubref=FREEASSET

## 보너스 (선택) 에셋

| 에셋 | 용도 | 링크 |
|---|---|---|
| DOTween (HOTween v2) | UI 팝업/점수 카운트/반동 트윈 연출 추가용 | https://assetstore.unity.com/packages/tools/animation/dotween-hotween-v2-27676?clickref=1011lzwuhv2K&utm_source=partnerize&utm_medium=affiliate&utm_campaign=unity_affiliate |
| Effect textures and prefabs | 총구 섬광/연기/충격파 텍스처·프리팹 보강 | https://assetstore.unity.com/packages/vfx/particles/effect-textures-and-prefabs-109031 |
| Starter Assets - FirstPerson | Unity 공식 1인칭 컨트롤러 (참고/비교용) | http://assetstore.unity.com/packages/essentials/starter-assets-firstperson-updates-in-new-charactercontroller-pa-196525 |

> ⚠️ Starter Assets - FirstPerson 주의: Unity 2022.3 기준 이 패키지는
> URP에서만 호환됩니다. 이 프로젝트는 Built-in Render Pipeline이므로
> 그대로 Import하면 머티리얼/입력 의존성 문제가 생길 수 있어,
> **기본 컨트롤러는 자체 `PlayerController.cs`를 유지**하고
> Starter Assets는 구조 비교·발표 참고용으로만 표기합니다.
> Package Manager의 Cinemachine / TextMesh Pro / ProBuilder(전부 무료 공식 패키지)는
> Built-in에서도 문제없이 쓸 수 있어, 카메라 흔들림·HUD 텍스트·맵 블로킹 확장용으로 권장합니다.

## 발표에서 어필할 포인트 (+alpha)

- "에셋을 직접 만든 척"이 아니라, **에셋 파이프라인을 설계**했다고 설명하세요.
  `FreeAssetBridge`(연결 다리) + `FreeAssetSetup`(자동 탐색/연결 에디터 도구) +
  에셋이 없을 때의 폴백까지가 본인 코드입니다.
- 출처 표기: 위 표와 링크를 보고서에 그대로 넣으면 에셋 출처가 투명해집니다.
- 라이선스: 에셋스토어 Standard EULA는 프로젝트에 포함해 빌드·제출하는 것을
  허용하지만, 원본 파일을 따로 재배포하는 것은 금지합니다. 그래서 이 패키지는
  에셋 파일 자체가 아니라 **연결 코드**만 담고 있습니다.

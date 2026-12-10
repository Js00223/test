using UnityEngine;

namespace FPSFinal
{
    // [무료 에셋 연동] Free Sound Effects Pack Starter (Olivier Girardot, 무료)
    // 사격/재장전/폭발/피격/빈 탄창/Wave 클리어 사운드를 한 곳에서 재생한다.
    // 클립이 비어 있으면 조용히 넘어가므로, 에셋을 안 받아도 게임은 그대로 동작한다.
    // 클립 자동 연결: 에디터 메뉴 FPS Final Project > 3. Auto-Link Free Assets
    public class AudioManager : MonoBehaviour
    {
        public static AudioManager Instance { get; private set; }

        [Header("Free SFX Pack - Weapon")]
        public AudioClip shootClip;
        public AudioClip emptyClickClip;
        public AudioClip reloadStartClip;
        public AudioClip reloadEndClip;
        [Header("Free SFX Pack - Combat")]
        public AudioClip explosionClip;
        public AudioClip hitClip;
        public AudioClip enemyDieClip;
        public AudioClip playerHurtClip;
        [Header("Free SFX Pack - Game Flow")]
        public AudioClip waveClearClip;
        public AudioClip bossWarningClip;
        public AudioClip gameClearClip;
        public AudioClip gameOverClip;

        AudioSource source;
        AudioSource uiSource;

        void Awake()
        {
            if (Instance != null && Instance != this) { Destroy(gameObject); return; }
            Instance = this;
            source = gameObject.AddComponent<AudioSource>();
            source.playOnAwake = false; source.spatialBlend = 0f;
            uiSource = gameObject.AddComponent<AudioSource>();
            uiSource.playOnAwake = false; uiSource.spatialBlend = 0f;
        }

        void Play(AudioClip clip, float volume = 1f, float pitch = 1f)
        {
            if (clip == null || source == null) return;
            source.pitch = pitch;
            source.PlayOneShot(clip, volume);
        }
        void PlayUI(AudioClip clip, float volume = 1f)
        {
            if (clip == null || uiSource == null) return;
            uiSource.PlayOneShot(clip, volume);
        }

        // 3D 위치 사운드 (폭발 등): 임시 AudioSource로 거리감 있게 재생
        public void PlayAtPoint(AudioClip clip, Vector3 pos, float volume = 1f)
        {
            if (clip == null) return;
            AudioSource.PlayClipAtPoint(clip, pos, volume);
        }

        public void PlayShoot() => Play(shootClip, 0.7f, Random.Range(0.95f, 1.05f));
        public void PlayEmptyClick() => Play(emptyClickClip, 0.8f);
        public void PlayReloadStart() => Play(reloadStartClip, 0.9f);
        public void PlayReloadEnd() => Play(reloadEndClip, 0.9f);
        public void PlayExplosion(Vector3 pos) => PlayAtPoint(explosionClip, pos, 1f);
        public void PlayHit() => Play(hitClip, 0.5f, Random.Range(0.9f, 1.1f));
        public void PlayEnemyDie() => Play(enemyDieClip, 0.6f);
        public void PlayPlayerHurt() => Play(playerHurtClip, 0.8f);
        public void PlayWaveClear() => PlayUI(waveClearClip, 0.9f);
        public void PlayBossWarning() => PlayUI(bossWarningClip, 1f);
        public void PlayGameClear() => PlayUI(gameClearClip, 1f);
        public void PlayGameOver() => PlayUI(gameOverClip, 1f);
    }
}

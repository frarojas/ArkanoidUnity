using UnityEngine;
using UnityEngine.InputSystem;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance { get; private set; }

    [Header("Audio Sources")]
    [SerializeField] private AudioSource musicSource;
    [SerializeField] private AudioSource sfxSource;

    [Header("Música")]
    [SerializeField] private AudioClip backgroundMusic;
    [Range(0f, 1f)] [SerializeField] private float musicVolume = 0.35f;

    [Header("Efectos de Sonido (SFX)")]
    [SerializeField] private AudioClip paddleBounceSfx;
    [SerializeField] private AudioClip wallBounceSfx;
    [SerializeField] private AudioClip brickHitSfx;
    [SerializeField] private AudioClip brickBreakSfx;
    [SerializeField] private AudioClip powerUpSfx;
    [SerializeField] private AudioClip loseLifeSfx;
    [SerializeField] private AudioClip victorySfx;
    [SerializeField] private AudioClip gameOverSfx;
    [SerializeField] private AudioClip uiClickSfx;
    [Range(0f, 1f)] [SerializeField] private float sfxVolume = 0.75f;

    public bool IsMuted { get; private set; }

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(gameObject);

        IsMuted = PlayerPrefs.GetInt("Muted", 0) == 1;
        ApplyMuteState();

        if (musicSource != null && backgroundMusic != null)
        {
            musicSource.clip = backgroundMusic;
            musicSource.loop = true;
            musicSource.volume = musicVolume;
            musicSource.Play();
        }
    }

    private void OnEnable()
    {
        Brick.OnBrickHit += HandleBrickHit;
        Brick.OnBrickDestroyed += HandleBrickDestroyed;
        PowerUpPickup.OnPowerUpCollected += HandlePowerUp;
        KillZone.OnLastBallLost += HandleLoseLife;
    }

    private void OnDisable()
    {
        Brick.OnBrickHit -= HandleBrickHit;
        Brick.OnBrickDestroyed -= HandleBrickDestroyed;
        PowerUpPickup.OnPowerUpCollected -= HandlePowerUp;
        KillZone.OnLastBallLost -= HandleLoseLife;
    }

    private void Update()
    {
        // En WebGL los navegadores pausan el audio hasta la primera interacción del usuario
        if (!IsMuted && musicSource != null && backgroundMusic != null && !musicSource.isPlaying)
        {
            bool interacted =
                (Keyboard.current != null && Keyboard.current.anyKey.wasPressedThisFrame) ||
                (Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame);
            if (interacted)
                musicSource.Play();
        }

        if (Keyboard.current != null && Keyboard.current.mKey.wasPressedThisFrame)
            ToggleMute();
    }

    public void ToggleMute()
    {
        IsMuted = !IsMuted;
        PlayerPrefs.SetInt("Muted", IsMuted ? 1 : 0);
        PlayerPrefs.Save();
        ApplyMuteState();
    }

    private void ApplyMuteState()
    {
        if (musicSource != null) musicSource.mute = IsMuted;
        if (sfxSource != null) sfxSource.mute = IsMuted;
    }

    private void PlaySfx(AudioClip clip, float pitchVariation = 0.05f)
    {
        if (IsMuted || clip == null || sfxSource == null) return;
        sfxSource.pitch = 1f + Random.Range(-pitchVariation, pitchVariation);
        sfxSource.PlayOneShot(clip, sfxVolume);
    }

    private void HandleBrickHit(Brick _) => PlaySfx(brickHitSfx);
    private void HandleBrickDestroyed(Brick _) => PlaySfx(brickBreakSfx, 0.08f);
    private void HandlePowerUp(PowerUpType _) => PlaySfx(powerUpSfx, 0f);
    private void HandleLoseLife() => PlaySfx(loseLifeSfx, 0f);

    public void PlayPaddleBounce() => PlaySfx(paddleBounceSfx);
    public void PlayWallBounce() => PlaySfx(wallBounceSfx);
    public void PlayVictory() => PlaySfx(victorySfx, 0f);
    public void PlayGameOver() => PlaySfx(gameOverSfx, 0f);
    public void PlayUIClick() => PlaySfx(uiClickSfx, 0f);
}
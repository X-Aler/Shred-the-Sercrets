using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance { get; private set; }

    [Header("SFX")]
    [Tooltip("Единый источник для коротких звуков (клики)")]
    [SerializeField] private AudioSource sfxSource;

    private const float FadeSeconds = 0.15f;
    private const float RepeatDelay = 0.12f;

    private sealed class Loop
    {
        public AudioSource Source;
        public Coroutine Fade;
        public int Users;
    }

    private readonly Dictionary<AudioClip, Loop> _loops = new();
    private readonly Dictionary<AudioClip, float> _lastPlayTimes = new();

    [SerializeField] public AudioClip buttonSound;
    [SerializeField] public AudioClip buySound;
    [SerializeField] public AudioClip coinSound;
    [SerializeField] public AudioClip crankSound;
    [SerializeField] public AudioClip documentTakeSound;
    [SerializeField] public AudioClip OST;
    [SerializeField] public AudioClip RecyclerSound;
    [SerializeField] public AudioClip ShradderSound;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);

        PlayLoopingSound(OST, 0.1f);
    }

    /// <summary>
    /// Проигрывает короткий звук поверх остальных (клики мышкой, эффекты)
    /// </summary>
    public void PlaySFX(AudioClip clip)
    {
        if (clip == null || sfxSource == null) return;

        float now = Time.unscaledTime;
        if (_lastPlayTimes.TryGetValue(clip, out float last) && now - last < RepeatDelay) return;
        _lastPlayTimes[clip] = now;

        float volume = clip == buttonSound || clip == buySound ? 0.2f : 0.5f;
        sfxSource.PlayOneShot(clip, volume);
    }

    /// <summary>
    /// Включает зацикленный звук (фоновая музыка или долгий процесс шредера)
    /// </summary>
    public void PlayLoopingSound(AudioClip clip, float volume)
    {
        if (clip == null) return;

        if (!_loops.TryGetValue(clip, out Loop loop))
        {
            var source = gameObject.AddComponent<AudioSource>();
            source.playOnAwake = false;
            source.spatialBlend = 0f;
            source.clip = clip;
            source.loop = true;
            source.volume = 0f;
            loop = new Loop { Source = source };
            _loops.Add(clip, loop);
        }

        // All active shredders share one voice, regardless of how many are running.
        loop.Users++;
        if (loop.Users > 1) return;
        if (!loop.Source.isPlaying) loop.Source.Play();
        FadeTo(loop, volume);
    }

    /// <summary>
    /// Останавливает ТОЛЬКО переданный зацикленный звук
    /// </summary>
    public void StopLoopingSound(AudioClip clip)
    {
        if (clip == null || !_loops.TryGetValue(clip, out Loop loop) || loop.Users == 0) return;
        loop.Users--;
        if (loop.Users == 0) FadeTo(loop, 0f);
    }

    private void FadeTo(Loop loop, float volume)
    {
        if (loop.Fade != null) StopCoroutine(loop.Fade);
        loop.Fade = StartCoroutine(FadeVolume(loop, volume));
    }

    private IEnumerator FadeVolume(Loop loop, float target)
    {
        float start = loop.Source.volume;
        for (float elapsed = 0f; elapsed < FadeSeconds; elapsed += Time.deltaTime)
        {
            loop.Source.volume = Mathf.SmoothStep(start, target, elapsed / FadeSeconds);
            yield return null;
        }

        loop.Source.volume = target;
        if (target == 0f) loop.Source.Stop();
        loop.Fade = null;
    }
}

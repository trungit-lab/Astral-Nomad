using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.SceneManagement;

public class AudioManager : MonoBehaviour
{
    public static AudioManager instance;
    public Sound[] musicSound, sfxSound;
    public AudioSource musicSource, sfxSource;
    public AudioMixer myMixer;

    [SerializeField, Min(1)] private int maxSfxVoices = 12;
    [SerializeField, Min(0f)] private float rapidSfxInterval = 0.08f;
    [SerializeField, Range(0.01f, 1f)] private float enabledVolume = 0.7f;
    [SerializeField, Range(0f, 1f)] private float musicGain = 0.65f;
    [SerializeField, Range(0f, 1f)] private float combatGain = 0.55f;
    [SerializeField, Range(0f, 1f)] private float feedbackGain = 0.8f;

    private static readonly string[] HitSounds = { Tags.Hit1, Tags.Hit2, Tags.Hit3 };

    private readonly List<AudioSource> sfxVoices = new();
    private readonly List<OwnedLoop> loops = new();
    private readonly Dictionary<string, float> lastSfxTime = new();
    private AudioClip firstTrack;
    private AudioClip secondTrack;
    private AudioClip nextTrack;
    private AudioClip musicOverride;
    private GameObject musicOverrideOwner;
    private Coroutine musicFade;
    private float musicVolume;
    private float sfxVolume;

    private sealed class OwnedLoop
    {
        public GameObject Owner;
        public AudioSource Source;
    }

    public bool MusicEnabled => PlayerPrefs.GetInt("musicOn", 1) == 1;
    public bool SfxEnabled => PlayerPrefs.GetInt("sfxOn", 1) == 1;

    private void Awake()
    {
        if (instance != null)
        {
            Destroy(gameObject);
            return;
        }

        instance = this;
        transform.SetParent(null);
        DontDestroyOnLoad(gameObject);
        musicVolume = musicSource.volume * musicGain;
        musicSource.volume = musicVolume;
        sfxVolume = sfxSource.volume;
        sfxVoices.Add(sfxSource);
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    private void Start()
    {
        ApplyVolume("Music", MusicEnabled);
        ApplyVolume("Sfx", SfxEnabled);
    }

    private void OnDestroy()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
        if (instance == this)
            instance = null;
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        if (mode != LoadSceneMode.Single)
            return;

        StopAlternatingMusic();
        lastSfxTime.Clear();
        foreach (var voice in sfxVoices)
            voice.Stop();
    }

    private void Update()
    {
        if (musicOverride == null && nextTrack != null && !musicSource.isPlaying)
            PlayNextTrack();

        for (int i = loops.Count - 1; i >= 0; i--)
        {
            var loop = loops[i];
            if (loop.Owner == null || !loop.Owner.activeInHierarchy)
                RemoveLoop(i);
            else
                loop.Source.mute = !IsObjectVisible(loop.Owner);
        }
    }

    public void SetMusicEnabled(bool enabled)
    {
        PlayerPrefs.SetInt("musicOn", enabled ? 1 : 0);
        ApplyVolume("Music", enabled);
        PlayerPrefs.Save();
        PlaySFX(enabled ? Tags.SettingOn : Tags.SettingOff, gameObject);
    }

    public void SetSfxEnabled(bool enabled)
    {
        PlayerPrefs.SetInt("sfxOn", enabled ? 1 : 0);
        ApplyVolume("Sfx", enabled);
        PlayerPrefs.Save();
        if (enabled)
            PlaySFX(Tags.SettingOn, gameObject);
        else
            foreach (var voice in sfxVoices)
                voice.Stop();
    }

    private void ApplyVolume(string parameter, bool enabled)
    {
        myMixer.SetFloat(parameter, enabled ? Mathf.Log10(enabledVolume) * 20f : -80f);
    }

    private static AudioClip FindClip(Sound[] sounds, string name)
    {
        return Array.Find(sounds, sound => sound != null && sound.name == name)?.clip;
    }

    private static bool IsObjectVisible(GameObject caller)
    {
        if (caller == null)
            return false;

        var renderer = caller.GetComponent<Renderer>();
        if (renderer == null)
            return true;
        var camera = Camera.main;
        return camera == null ||
            GeometryUtility.TestPlanesAABB(GeometryUtility.CalculateFrustumPlanes(camera), renderer.bounds);
    }

    public void PlayMusic(string name, GameObject owner = null)
    {
        var clip = FindClip(musicSound, name);
        if (clip == null || (musicOverride == clip && musicOverrideOwner == owner && musicFade == null))
            return;

        CancelMusicFade();
        musicOverride = clip;
        musicOverrideOwner = owner;
        PlayTrack(clip, true);
    }

    public void StopMusic(string name, GameObject owner = null)
    {
        if (musicOverride != null && musicOverrideOwner == owner &&
            musicOverride == FindClip(musicSound, name) && musicFade == null)
            musicFade = StartCoroutine(FadeOutOverride());
    }

    public void PlayAlternatingMusic(string music1, string music2)
    {
        var first = FindClip(musicSound, music1);
        var second = FindClip(musicSound, music2);
        if (first == null && second == null)
            return;
        if (firstTrack == first && secondTrack == second && musicOverride == null)
            return;

        StopAlternatingMusic();
        firstTrack = first;
        secondTrack = second;
        nextTrack = first ?? second;
        if (first != null && second != null && UnityEngine.Random.Range(0, 2) == 1)
            nextTrack = second;
        PlayNextTrack();
    }

    public void StopAlternatingMusic()
    {
        CancelMusicFade();
        firstTrack = secondTrack = nextTrack = musicOverride = null;
        musicOverrideOwner = null;
        musicSource.Stop();
        musicSource.clip = null;
        for (int i = loops.Count - 1; i >= 0; i--)
            RemoveLoop(i);
    }

    private void PlayNextTrack()
    {
        var clip = nextTrack;
        nextTrack = (clip == firstTrack ? secondTrack : firstTrack) ?? clip;
        PlayTrack(clip, false);
    }

    private void PlayTrack(AudioClip clip, bool loop)
    {
        musicSource.clip = clip;
        musicSource.loop = loop;
        musicSource.Play();
    }

    private IEnumerator FadeOutOverride()
    {
        float endTime = Time.unscaledTime + 1f;
        while (Time.unscaledTime < endTime)
        {
            musicSource.volume = musicVolume * (endTime - Time.unscaledTime);
            yield return null;
        }

        musicSource.Stop();
        musicSource.clip = null;
        musicSource.volume = musicVolume;
        musicOverride = null;
        musicOverrideOwner = null;
        musicFade = null;
    }

    private void CancelMusicFade()
    {
        if (musicFade == null)
            return;

        StopCoroutine(musicFade);
        musicFade = null;
        musicSource.volume = musicVolume;
    }

    public void PlaySFX(string name, GameObject caller)
    {
        if (!SfxEnabled || !IsObjectVisible(caller))
            return;

        var clip = FindClip(sfxSound, name);
        if (clip == null)
            return;

        string cooldownKey = name switch
        {
            Tags.Hit1 or Tags.Hit2 or Tags.Hit3 => Tags.Hit1,
            Tags.Pistol or Tags.Laser or Tags.EntityLaser or Tags.Missile or Tags.Destroy => name,
            _ => null
        };
        if (cooldownKey != null && lastSfxTime.TryGetValue(cooldownKey, out float lastTime) &&
            Time.unscaledTime - lastTime < rapidSfxInterval)
            return;

        int priority = name switch
        {
            Tags.Victory or Tags.Defeat or Tags.BigBang => 32,
            Tags.ClickButton or Tags.SettingOn or Tags.SettingOff or Tags.SelectSystem
                or Tags.Eat or Tags.EntityDestroy => 64,
            _ => 128
        };
        var voice = GetVoice(priority);
        if (voice == null)
            return;

        voice.Stop();
        voice.priority = priority;
        voice.volume = sfxVolume * (priority == 128 ? combatGain : feedbackGain);
        voice.loop = false;
        voice.clip = clip;
        voice.Play();
        if (cooldownKey != null)
            lastSfxTime[cooldownKey] = Time.unscaledTime;
    }

    private AudioSource GetVoice(int priority)
    {
        AudioSource lowestPriorityVoice = null;
        foreach (var voice in sfxVoices)
        {
            if (!voice.isPlaying)
                return voice;
            if (lowestPriorityVoice == null || voice.priority > lowestPriorityVoice.priority)
                lowestPriorityVoice = voice;
        }

        if (sfxVoices.Count >= maxSfxVoices)
            return lowestPriorityVoice != null && lowestPriorityVoice.priority > priority ? lowestPriorityVoice : null;

        var newVoice = CreateSfxSource();
        sfxVoices.Add(newVoice);
        return newVoice;
    }

    private AudioSource CreateSfxSource()
    {
        var source = sfxSource.gameObject.AddComponent<AudioSource>();
        source.playOnAwake = false;
        source.outputAudioMixerGroup = sfxSource.outputAudioMixerGroup;
        source.volume = sfxVolume;
        source.pitch = sfxSource.pitch;
        source.spatialBlend = 0f;
        return source;
    }

    public void PlayLoopingSFX(string name, GameObject caller)
    {
        if (caller == null)
            return;

        var clip = FindClip(sfxSound, name);
        if (clip == null)
            return;

        foreach (var loop in loops)
        {
            if (loop.Owner != caller)
                continue;
            if (loop.Source.clip != clip)
            {
                loop.Source.clip = clip;
                loop.Source.Play();
            }
            return;
        }

        var source = CreateSfxSource();
        source.clip = clip;
        source.loop = true;
        source.mute = !IsObjectVisible(caller);
        source.Play();
        loops.Add(new OwnedLoop { Owner = caller, Source = source });
    }

    public void StopLoopingSFX(GameObject caller)
    {
        for (int i = loops.Count - 1; i >= 0; i--)
        {
            if (loops[i].Owner == caller)
                RemoveLoop(i);
        }
    }

    private void RemoveLoop(int index)
    {
        var source = loops[index].Source;
        source.Stop();
        Destroy(source);
        loops.RemoveAt(index);
    }

    public void PlaySoundBt(GameObject caller)
    {
        PlaySFX(Tags.ClickButton, caller);
    }

    public void RandomPlayHit(GameObject caller)
    {
        PlaySFX(HitSounds[UnityEngine.Random.Range(0, HitSounds.Length)], caller);
    }
}

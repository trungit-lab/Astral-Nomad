using System;
using System.Collections;
using UnityEngine;
using UnityEngine.Audio;

public class AudioManager : MonoBehaviour
{
    public static AudioManager instance;
    public Sound[] musicSound, sfxSound;
    public AudioSource musicSource, sfxSource;
    public AudioMixer myMixer;

    private Sound s;

    private void Awake()
    {
        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    private bool IsObjectVisible(GameObject obj)
    {
        Renderer renderer = obj.GetComponent<Renderer>();
        if (renderer != null)
        {
            var planes = GeometryUtility.CalculateFrustumPlanes(Camera.main);
            var point = renderer.bounds;
            return GeometryUtility.TestPlanesAABB(planes, point);
        }
        else
            return true;
    }

    public void PlayMusic(string name)
    {
        s = Array.Find(musicSound, x => x.name == name);
        if (s != null)
        {
            musicSource.clip = s.clip;
            musicSource.Play();
        }
    }

    public void PlaySFX(string name, GameObject caller)
    {
        if (IsObjectVisible(caller))
        {
            s = Array.Find(sfxSound, x => x.name == name);
            if (s != null)
            {
                sfxSource.PlayOneShot(s.clip);
            }
        }
    }

    public void StopMusic(string name)
    {
        s = Array.Find(musicSound, x => x.name == name);
        if (s != null && musicSource.clip == s.clip)
        {
            StartCoroutine(FadeOutAndStop(musicSource, 1f));
        }
    }

    private IEnumerator FadeOutAndStop(AudioSource audioSource, float fadeDuration)
    {
        float startVolume = audioSource.volume;

        while (audioSource.volume > 0)
        {
            audioSource.volume -= startVolume * Time.deltaTime / fadeDuration;
            yield return null;
        }

        audioSource.Stop();
        audioSource.volume = startVolume;
    }

    public void PlayLoopingSFX(string name, GameObject caller)
    {
        if (IsObjectVisible(caller))
        {
            s = Array.Find(sfxSound, x => x.name == name);
            if (s != null)
            {
                sfxSource.clip = s.clip;
                sfxSource.loop = true;
                sfxSource.Play();
            }
        }
    }

    public void StopLoopingSFX(GameObject caller)
    {
        if (IsObjectVisible(caller))
        {
            sfxSource.loop = false;
            sfxSource.Stop();
        }
    }

    public void PlaySoundBt(GameObject caller)
    {
        PlaySFX(Tags.ClickButton, caller);
    }

    public void RandomPlayHit(GameObject caller)
    {
        string[] hitSounds = { Tags.Hit1, Tags.Hit2, Tags.Hit3 };
        int randomIndex = UnityEngine.Random.Range(0, hitSounds.Length);
        string randomSound = hitSounds[randomIndex];
        PlaySFX(randomSound, caller);
    }

    public void PlayAlternatingMusic(string music1, string music2)
    {
        StopAllCoroutines();
        StartCoroutine(PlayMusicAlternating(music1, music2));
    }

    private IEnumerator PlayMusicAlternating(string music1, string music2)
    {
        bool playFirstMusic1 = UnityEngine.Random.Range(0, 2) == 0;

        while (true)
        {
            if (playFirstMusic1)
            {
                PlayMusic(music1);
                yield return new WaitUntil(() => !musicSource.isPlaying);
                PlayMusic(music2);
            }
            else
            {
                PlayMusic(music2);
                yield return new WaitUntil(() => !musicSource.isPlaying);
                PlayMusic(music1);
            }

            playFirstMusic1 = !playFirstMusic1;
        }
    }

    public void StopAlternatingMusic()
    {
        StopAllCoroutines();
        musicSource.Stop();
    }
}

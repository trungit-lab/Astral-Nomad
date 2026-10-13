using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ControlMusicSFX : MonoBehaviour
{
    [Header("===========Music")]
    [SerializeField] private Button musicButton;
    [SerializeField] private GameObject ONMusic;
    [SerializeField] private GameObject OffMusic;

    [Space]
    [Header("===========SFX")]
    [SerializeField] private Button sfxButton;
    [SerializeField] private GameObject OnSFX;
    [SerializeField] private GameObject OffSFX;

    private bool isMusicOn;
    private bool isSfxOn;
    private bool isInitialized;

    private void Start()
    {
        if (PlayerPrefs.HasKey("musicOn"))
            LoadSettings();
        else
        {
            isMusicOn = true;
            isSfxOn = true;
            UpdateMusic(false);
            UpdateSfx(false);
        }

        musicButton.onClick.AddListener(() => ToggleMusic(true));
        sfxButton.onClick.AddListener(() => ToggleSfx(true));

        isInitialized = true; // Settings are now initialized
    }

    private void ToggleMusic(bool playSound)
    {
        isMusicOn = !isMusicOn;
        UpdateMusic(playSound);
    }

    private void ToggleSfx(bool playSound)
    {
        isSfxOn = !isSfxOn;
        UpdateSfx(playSound);
    }

    private void UpdateMusic(bool playSound)
    {
        if (isMusicOn)
        {
            ONMusic.SetActive(true);
            OffMusic.SetActive(false);
            if (playSound && isInitialized)
                AudioManager.instance.PlaySFX(Tags.SettingOn, this.gameObject);
            AudioManager.instance.myMixer.SetFloat("Music", Mathf.Log10(0.7f) * 20);
        }
        else
        {
            ONMusic.SetActive(false);
            OffMusic.SetActive(true);
            if (playSound && isInitialized)
                AudioManager.instance.PlaySFX(Tags.SettingOff, this.gameObject);
            AudioManager.instance.myMixer.SetFloat("Music", -80);
        }
        PlayerPrefs.SetInt("musicOn", isMusicOn ? 1 : 0);
    }

    private void UpdateSfx(bool playSound)
    {
        if (isSfxOn)
        {
            OnSFX.SetActive(true);
            OffSFX.SetActive(false);
            if (playSound && isInitialized)
                AudioManager.instance.PlaySFX(Tags.SettingOn, this.gameObject);
            AudioManager.instance.myMixer.SetFloat("Sfx", Mathf.Log10(.7f) * 20);
        }
        else
        {
            OnSFX.SetActive(false);
            OffSFX.SetActive(true);
            if (playSound && isInitialized)
                AudioManager.instance.PlaySFX(Tags.SettingOff, this.gameObject);
            AudioManager.instance.myMixer.SetFloat("Sfx", -80);
        }
        PlayerPrefs.SetInt("sfxOn", isSfxOn ? 1 : 0);
    }

    private void LoadSettings()
    {
        isMusicOn = PlayerPrefs.GetInt("musicOn") == 1;
        isSfxOn = PlayerPrefs.GetInt("sfxOn") == 1;

        UpdateMusic(false);
        UpdateSfx(false);
    }
}

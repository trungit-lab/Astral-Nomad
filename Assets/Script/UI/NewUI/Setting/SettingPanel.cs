using UnityEngine;
using Solar;
using UnityEngine.UI;
using UnityEngine.Localization.Settings;
using UnityEngine.SceneManagement;
using System.Collections.Generic;

public class SettingPanel : Panel
{
    [Header("---------- Button ---------")]
    [SerializeField] Button SaveExitBtn;
    [SerializeField] Button continuesBtn;

    [Header("----- language")]
    [SerializeField] List<Sprite> imageStatus;
    [SerializeField] Button EnglishBt;
    [SerializeField] Button SpainBt;

    [Header("===========Music")]
    [SerializeField] Button musicButton;
    [SerializeField] Button sfxButton;

    private bool isMusicOn;
    private bool isSfxOn;
    private bool isInitialized;

    //[Header("---- Other")]
    //[SerializeField] Camera _cam;
    //[SerializeField] Character Player;

    protected override void Start()
    {
        base.Start();

        int savedLanguageIndex = SaveManager.Instance.save.LanguageCount;
        SetLanguage(savedLanguageIndex);
        SetupLanguageUI(savedLanguageIndex);

        EnglishBt.onClick.AddListener(OnEnlishBtn);
        SpainBt.onClick.AddListener(OnSpainBtn);
        SaveExitBtn.onClick.AddListener(OnSaveClick);
        continuesBtn.onClick.AddListener(OnContinuesClick);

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

        isInitialized = true;
    }

    private void OnEnable()
    {
        UpdateTimeExt.PauseGame(true);
    }

    private void OnDisable()
    {
        UpdateTimeExt.PauseGame(false);
    }

    public void OnSaveClick()
    {
        AudioManager.instance.PlaySoundBt(gameObject);
        //SaveManager.Instance.SavePlayerPosition(Player, _cam);
        //SaveManager.Instance.SaveSatellites(Player);
        //SaveManager.Instance.save.haveData = true;
        UpdateTimeExt.PauseGame(false);
        SceneManager.LoadScene(0);
    }

    public void OnContinuesClick()
    {
        UpdateTimeExt.PauseGame(false);
        HUDSystem.Instance.Hide<SettingPanel>();
    }


    #region --------------------------------------- Set up language
    private void OnEnlishBtn()
    {
        SetupLanguageUI(1);
        SetLanguage(1);
    }

    private void OnSpainBtn()
    {
        SetupLanguageUI(2);
        SetLanguage(2);
    }

    private void SetupLanguageUI(int languageIndex)
    {
        if (languageIndex == 1)
        {
            EnglishBt.GetComponent<Image>().sprite = imageStatus[0];
            SpainBt.GetComponent<Image>().sprite = imageStatus[1];
        }
        else
        {
            EnglishBt.GetComponent<Image>().sprite = imageStatus[1];
            SpainBt.GetComponent<Image>().sprite = imageStatus[0];
        }
    }

    private void SetLanguage(int languageIndex)
    {
        LocalizationSettings.SelectedLocale = LocalizationSettings.AvailableLocales.Locales[languageIndex];

        SaveManager.Instance.save.LanguageCount = languageIndex;
        SaveManager.Instance.Save();
    }
    #endregion

    #region ----------------------------------------- sound & music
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
        var a = musicButton.GetComponent<SoundMusicUI>();
        a.Setup(isMusicOn);

        if (isMusicOn)
        {
            if (playSound && isInitialized)
                AudioManager.instance.PlaySFX(Tags.SettingOn, this.gameObject);
            AudioManager.instance.myMixer.SetFloat("Music", Mathf.Log10(0.7f) * 20);
        }
        else
        {
            if (playSound && isInitialized)
                AudioManager.instance.PlaySFX(Tags.SettingOff, this.gameObject);
            AudioManager.instance.myMixer.SetFloat("Music", -80);
        }
        PlayerPrefs.SetInt("musicOn", isMusicOn ? 1 : 0);
    }

    private void UpdateSfx(bool playSound)
    {
        var b = sfxButton.GetComponent<SoundMusicUI>();
        b.Setup(isSfxOn);

        if (isSfxOn)
        {
            if (playSound && isInitialized)
                AudioManager.instance.PlaySFX(Tags.SettingOn, this.gameObject);
            AudioManager.instance.myMixer.SetFloat("Sfx", Mathf.Log10(.7f) * 20);
        }
        else
        {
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
    #endregion
}

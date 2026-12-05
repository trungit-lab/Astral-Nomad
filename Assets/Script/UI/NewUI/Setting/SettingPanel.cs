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

    //[Header("---- Other")]
    //[SerializeField] Camera _cam;
    //[SerializeField] Character Player;

    protected override void Start()
    {
        base.Start();

        int savedLanguageIndex = ValidLanguageIndex(SaveManager.Instance.save.LanguageCount);
        SetLanguage(savedLanguageIndex);
        SetupLanguageUI(savedLanguageIndex);

        EnglishBt.onClick.AddListener(OnEnlishBtn);
        SpainBt.onClick.AddListener(OnSpainBtn);
        SaveExitBtn.onClick.AddListener(OnSaveClick);
        continuesBtn.onClick.AddListener(OnContinuesClick);

        RefreshAudioButtons();
        musicButton.onClick.AddListener(ToggleMusic);
        sfxButton.onClick.AddListener(ToggleSfx);
    }

    private void OnEnable()
    {
        UpdateTimeExt.PauseGame(true);
        RefreshAudioButtons();
    }

    private void OnDisable()
    {
        UpdateTimeExt.PauseGame(false);
        if (GameManager.instance)
            GameManager.instance.ResumeFromPause();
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
        AudioManager.instance?.PlaySoundBt(gameObject);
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

    // A damaged save can hold an index with no locale; fall back to the default (1).
    private static int ValidLanguageIndex(int languageIndex)
    {
        int count = LocalizationSettings.AvailableLocales.Locales.Count;
        if (languageIndex >= 0 && languageIndex < count)
            return languageIndex;
        return count > 1 ? 1 : 0;
    }

    private void SetLanguage(int languageIndex)
    {
        languageIndex = ValidLanguageIndex(languageIndex);
        if (languageIndex >= LocalizationSettings.AvailableLocales.Locales.Count)
            return;

        LocalizationSettings.SelectedLocale = LocalizationSettings.AvailableLocales.Locales[languageIndex];

        SaveManager.Instance.save.LanguageCount = languageIndex;
        SaveManager.Instance.Save();
    }
    #endregion

    #region ----------------------------------------- sound & music
    private void ToggleMusic()
    {
        var audio = AudioManager.instance;
        audio.SetMusicEnabled(!audio.MusicEnabled);
        RefreshAudioButtons();
    }

    private void ToggleSfx()
    {
        var audio = AudioManager.instance;
        audio.SetSfxEnabled(!audio.SfxEnabled);
        RefreshAudioButtons();
    }

    private void RefreshAudioButtons()
    {
        var audio = AudioManager.instance;
        if (audio == null)
            return;
        musicButton.GetComponent<SoundMusicUI>().Setup(audio.MusicEnabled);
        sfxButton.GetComponent<SoundMusicUI>().Setup(audio.SfxEnabled);
    }
    #endregion
}

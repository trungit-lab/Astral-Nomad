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

    private void Start()
    {
        RefreshButtons();
        musicButton.onClick.AddListener(ToggleMusic);
        sfxButton.onClick.AddListener(ToggleSfx);
    }

    private void OnEnable()
    {
        RefreshButtons();
    }

    private void ToggleMusic()
    {
        var audio = AudioManager.instance;
        audio.SetMusicEnabled(!audio.MusicEnabled);
        RefreshButtons();
    }

    private void ToggleSfx()
    {
        var audio = AudioManager.instance;
        audio.SetSfxEnabled(!audio.SfxEnabled);
        RefreshButtons();
    }

    private void RefreshButtons()
    {
        var audio = AudioManager.instance;
        if (audio == null)
            return;

        ONMusic.SetActive(audio.MusicEnabled);
        OffMusic.SetActive(!audio.MusicEnabled);
        OnSFX.SetActive(audio.SfxEnabled);
        OffSFX.SetActive(!audio.SfxEnabled);
    }
}

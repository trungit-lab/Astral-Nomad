using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class SoundMusicUI : MonoBehaviour
{
    [SerializeField] Image bgImage;
    [SerializeField] List<Sprite> bgImageForStatus;

    [SerializeField] GameObject OffUI;
    [SerializeField] GameObject OnUI;


    public void Setup(bool isOn)
    {
        OnUI.SetActive(isOn);
        OffUI.SetActive(!isOn);
        bgImage.sprite = isOn ? bgImageForStatus[0] : bgImageForStatus[1];
    }
}

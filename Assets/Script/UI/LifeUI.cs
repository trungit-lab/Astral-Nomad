using UnityEngine;
using UnityEngine.UI;

public class LifeUI : MonoBehaviour
{
    [SerializeField] private Image life1Image;
    [SerializeField] private Image life2Image;
    [SerializeField] private Sprite BlankLife;

    private void SetBlankLife()
    {
        life1Image.sprite = BlankLife;
    }

}

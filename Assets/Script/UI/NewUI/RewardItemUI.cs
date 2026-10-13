using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class RewardItemUI : MonoBehaviour
{
    [SerializeField] Image iconImage;
    [SerializeField] TextMeshProUGUI amountText;

    // Hàm này được gọi từ WinPanel để đổ dữ liệu vào
    public void Setup(RewardData data, int amount)
    {
        // 1. Set Icon
        if (data.icon != null)
            iconImage.sprite = data.icon;

        // 2. Set Số lượng
        amountText.text = amount.ToString();
    }
}
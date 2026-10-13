using UnityEngine;

[CreateAssetMenu(fileName = "New Reward Data", menuName = "Data/Reward Data")]
public class RewardData : ScriptableObject
{
    [Header("Identity")]
    public string id;           
    public string displayName;  
    public Sprite icon;         // Hình ảnh hiển thị trên UI
}
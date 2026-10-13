
using UnityEngine;

[CreateAssetMenu(fileName = "DPSParameters", menuName = "Scriptable Objects/DPSParameters")]
public class DPSParameters : ScriptableObject
{
    [Header("AOT")]
    public float cooldownAOT; // Thời gian nạp đạn
    public int damageAOT; // Sát thương gây ra
    public float timeActiveAOT; // Thời gian tồn tại
    public float distanceTraveledAOT; //Quãng đường di chuyển được

    [Header("AOM")]
    public float cooldownAOM; // Thời gian nạp đạn
    public int damageAOM; // Sát thương gây ra
    public float timeActiveAOM; // Thời gian tồn tại

    [Header("AOC")]
    public float cooldownAOC; // Thời gian nạp đạn
    public int damageAOC; // Sát thương gây ra
    public float timeActiveAOC; // Thời gian tồn tại
}

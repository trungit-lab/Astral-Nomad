using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Stardust : MonoBehaviour
{
    [SerializeField] private TMPro.TMP_Text _levelTxt;

    public int level;
    public CharStats stats;

    public void Init(int level, CharStats stats)
    {
        this.stats = stats;
        this.level = level;

        _levelTxt.text = this.level.ToString();
    }
}
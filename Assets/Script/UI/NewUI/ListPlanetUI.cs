using DG.Tweening;
using System;
using TMPro;
using UnityEngine;
using UnityEngine.TextCore.Text;
using UnityEngine.UI;

public class ListPlanetUI : MonoBehaviour
{
    [SerializeField] Image imagePlanet;
    public TextMeshProUGUI numberTxt;

    [Header("Health UI")]
    [SerializeField] Transform fillHealthBar;
    [SerializeField] Image fillHealth;
    [SerializeField] Transform fillXpBar;
    [SerializeField] Image fillXp;
    [SerializeField] Sprite imgDefault;


    private Player _player;

    public Animator animator;

    //public float CurrentHpUI;
    // private void Awake()
    // {
    //     animator.enabled = false;
    // }

    private void Awake()
    {
        _player = GameManager.instance.Player;
    }

    public void SetData(Sprite sprite, int count)
    {
        if (sprite != null)
        {
            imagePlanet.sprite = sprite;
        }
        numberTxt.text = count.ToString();
    }

    // Hàm cập nhật thanh máu 
    //private void UpdateHealthUI(float current, float max)
    //{
    //    if (fillHealth != null)
    //    {
    //        float targetFill = max > 0 ? current / max : 0f;
            
    //        fillHealth.fillAmount = targetFill;
    //    }
    //}

    public void UpdateUI(float currentHp, float maxHP, float currentXP, float maxXP)
    {
        if (fillXp != null)
        {
            float targetFill = maxXP > 0 ? currentXP / maxHP : 0f;

            fillXp.fillAmount = targetFill;
        }

        if (fillHealth != null)
        {
            float targetFill = maxHP > 0 ? currentHp / maxHP : 0f;

            fillHealth.fillAmount = targetFill;
        }
    }



    private void OnDisable()
    {
        //if (_player != null)
        //{
        //    _player.onHpChanged -= UpdateHealthUI;
        //    _player = null;
        //}
        fillXp.fillAmount = 0;
    }


    public void Init(Character character)
    {
        //if (_player != null)
        //{
        //    _player.onHpChanged -= UpdateHealthUI;
        //}
        var alpha = 0.35f;
        var level = 0;
        if (character != null)
        {
            imagePlanet.sprite = character.stats.sprite;
            var levelplanet = character.GetComponent<LevelPlanet>();
            level = character.LevelStatIndex + 1;
            alpha = 1f;

            // Đăng ký sự kiện:
            //_player.onHpChanged += UpdateHealthUI;

            if (fillHealth != null)
            {
                fillHealth.gameObject.SetActive(true); // Bật thanh máu lên
                fillHealthBar.gameObject.SetActive(true);
                fillXpBar.gameObject.SetActive(true);
                UpdateUI(character.CurrentHp, character.MaxHp, levelplanet.currentExp, levelplanet.maxExp);
            }
        }
        else
        {
            if(imgDefault != null)
                imagePlanet.sprite = imgDefault;
            // Nếu là ô trống
            if (fillHealth != null)
            {
                fillHealth.gameObject.SetActive(false); // Ẩn thanh máu đi
                fillHealthBar.gameObject.SetActive(false);
                fillXpBar.gameObject.SetActive(false);
            }
                
                
        }

        numberTxt.text = level.ToString();
        var c = imagePlanet.color;
        c.a = alpha;
        imagePlanet.color = c;
        
        c = numberTxt.color;
        c.a = alpha;
        imagePlanet.color = c;
    }


}

using AYellowpaper.SerializedCollections;
using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Solar
{
    public class UpgradeStatUI : MonoBehaviour
    {
        [SerializeField] TMP_Text _skillNameTxt;
        [SerializeField] TMP_Text _skillDesTxt;
        [SerializeField] Button _selectBtn;
        //[SerializeField] Image frame;
        //[SerializeField] private GameObject icon;
        //[SerializeField] Image iconChar;
        [SerializeField] Image iconSkill;
        [SerializeField] RectTransform rtGlowIcon;
        //[SerializeField] private GameObject fxSquare;

        [Header("Animation")]
        [SerializeField] Animator _animator;
        
        [Header("SkillRoller")]
        [SerializeField] SkillRoller skillRoller;
        
        private Sprite _skillSprite;
        private bool _isChar;
        private bool _isRolling;
        private BaseBuff _buffData;
        
        public void Init(BaseBuff baseBuff,string skillName, string skillDes, bool isChar, Sprite charSpite, Sprite skillSpite, Action callBack, bool canUpgrade = false, int level = 1)
        {
            _buffData = baseBuff;
            _animator.ResetTrigger("Done_Roll");
            skillRoller.gameObject.SetActive(true);
            if (rtGlowIcon != null)
            {
                rtGlowIcon.sizeDelta = new Vector2(rtGlowIcon.sizeDelta.x, 400);
            }

            _selectBtn.interactable = false;
            //fxSquare?.SetActive(true);
            //icon?.SetActive(false);
            _skillNameTxt?.gameObject.SetActive(false);
            _isChar = isChar;
            //iconChar.sprite = charSpite;
            _skillSprite = skillSpite;
             //iconSkill.sprite = skillSpite;
            _skillNameTxt.text = canUpgrade ? $"{skillName} Lv{level}" : skillName;

            _skillDesTxt.text = skillDes;
            // The card is reused from a pool: drop the previous handler so one click applies one upgrade.
            _selectBtn.onClick.RemoveAllListeners();
            _selectBtn.onClick.AddListener(() =>
            {
                _selectBtn.interactable = false;
                GameManager.instance.Player.joystick.gameObject.SetActive(true);
                LevelBattleSystem.instance.AddSelectedBuff(level,_buffData);
                callBack?.Invoke();
            });

            StartCoroutine(TurnOnInteractable());
        }

        private IEnumerator TurnOnInteractable()
        {
            yield return new WaitForSeconds(skillRoller.RollDuration);
            _selectBtn.interactable = true;
        }    

        public void InitListSkill(List<Sprite> skillSprites)
        {
            skillRoller.InitListSkill(skillSprites);
        }
        
        public void RollSkill()
        {
            skillRoller.gameObject.SetActive(true);
            skillRoller.RollSkill(_skillSprite, () =>
            {
                //fxSquare?.SetActive(false);
                _skillNameTxt.gameObject.SetActive(true);
                _animator?.SetTrigger("Done_Roll");
            });
        }

        public void ShowSkillInfo()
        {
            _selectBtn.interactable = true;
            //icon?.SetActive(_isChar);
            _skillDesTxt?.gameObject.SetActive(true);
            _skillNameTxt?.gameObject.SetActive(true);
        }
    }
    
    [Serializable]
    public class SkillRaritySpriteDict : SerializedDictionary<Rarity, Sprite>{}
}

using AYellowpaper.SerializedCollections;
using Skybull;
using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace Solar
{
    public class PanelLevelUp : Panel
    {
        // [SerializeField] private UpgradeStatUI upgradeSlots;
        [SerializeField] private Transform UiContain;
        [SerializeField] private UpgradeStatUIDict upgradeSlotsDict;
        [SerializeField] private Button skipButton;
        private LevelBattleSystem _levelBattleSystem;
        private List<GameObject> listBuff = new();

        private event Action<BuffData> closeLevelUp;

        protected override void Awake()
        {
            base.Awake();
        }

        public override void Show(object data = null, bool duplicated = false)
        {
            base.Show(data, duplicated);
            skipButton.gameObject.SetActive(false);
            skipButton.onClick?.AddListener(OnClickSkipButton);
        }

        public override void Hide(object data = null)
        {
            base.Hide(data);
            skipButton.gameObject.SetActive(false);
            skipButton.onClick?.RemoveListener(OnClickSkipButton);
        }

        public void Init(LevelBattleSystem levelBattleSystem)
        {
            _levelBattleSystem = levelBattleSystem;
            foreach (var upgradeStatUI in upgradeSlotsDict.Values)
            {
                upgradeStatUI.gameObject.CreatePool();
            }
        }

        private void OnClickSkipButton()
        {
            closeLevelUp?.Invoke(null);
            foreach(var  buff in listBuff)
            {
                buff.Recycle();
            }
            listBuff.Clear();
            gameObject.SetActive(false);
        }

        //private void Update()
        //{
        //    if (Input.GetKeyDown(KeyCode.D))
        //    {
        //        ShowStatUI();
        //    }
        //}

        public void ShowStatUI(System.Action<BuffData> onUpgradeChosen = null)
        {
            var buffDatas = _levelBattleSystem.GetBuff();
            closeLevelUp = onUpgradeChosen;
            if (buffDatas.Count <= 0)
            {
                skipButton.gameObject.SetActive(true);
                return;
            }
            foreach (var buff in buffDatas)
            {
                var buffValue = buff.buff.LevelConfig[buff.buffLevel];
                var buffDes = $"{buffValue.buffDescription}";
                var isBuffForChar = buff.buff.characterName != CharacterType.Asteroid;
                var buffRarity = buff.buff.rarity;

                upgradeSlotsDict[buffRarity].gameObject.Use(out var slot);
                listBuff.Add(slot);
                slot.transform.parent = UiContain;
                slot.transform.localScale = Vector3.one;
                slot.transform.localPosition = Vector3.zero;
                slot.transform.localRotation = Quaternion.identity;
                var slots = slot.GetComponent<UpgradeStatUI>();
                
                slots.InitListSkill(_levelBattleSystem.GetAllBuffSprite(buffRarity));
                slots.gameObject.SetActive(true);
                //slots.Init(buff.buff.Name, buffDes, isBuffForChar, buff.buff.charIcon, buff.buff.skillIcon,() => {
                slots.Init(buff.buff,buff.buff.Name, buffDes, isBuffForChar, buff.buff.charIcon, buff.buff.skillIcon,() => {
                    
                    onUpgradeChosen?.Invoke(buff);
                    onUpgradeChosen = null;
                    foreach(var  buff in listBuff)
                    {
                        buff.Recycle();
                    }
                    listBuff.Clear();
                    //gameObject.SetActive(false);
                    HUDSystem.Instance.Show<InGamePanel>();
                    HUDSystem.Instance.Hide<PanelLevelUp>();

                    GameManager.instance.OnGainExp?.Invoke();
                }, buff.canUpgrade, buff.buffLevel);
            }
        }

        public void ClosePanel()
        {
            Time.timeScale = 1;
            gameObject.SetActive(false);
        }


        //private void ApplyUpgrade(CharacterPartController character, DataLevelUpgrade upgrade)
        //{
        //    _levelBattleSystem.UpgradeCharacterStat(_levelBattleSystem.UpgradableParts, upgrade);
        //    onUpgradeChosen?.Invoke();
        //    gameObject.SetActive(false);
        //}
    }
    
    [Serializable]
    public class UpgradeStatUIDict : SerializedDictionary<Rarity, UpgradeStatUI> {}
}

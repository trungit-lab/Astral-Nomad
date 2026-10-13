using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Solar
{
    public class LevelBattleSystem : SingletonMono<LevelBattleSystem>
    {
        [SerializeField] LevelBattleData levelBattleData;
        [SerializeField] DataLevelUpgradeConfig _upgradeData;
        [SerializeField] BuffDataConfig buffData;
        [SerializeField] BuffDataContext buffContext;
        // [SerializeField] PanelLevelUp _panelLevelUp;
        [SerializeField] Image fillBar;
        [SerializeField] TMP_Text levelText;
        private int currentExp = 0;
        private int currentLevel = 0;
        private bool waitingForUpgrade = false;

        private List<BuffData> buffDatas = new();

        //public List<CharacterPartController> UpgradableParts = new();
        private Player player => GameManager.instance.Player;

        public int CurrentLevel => currentLevel;
        public int CurrentExp => currentExp;
        private List<BaseBuff> selectedBuffs = new();
        public List<BaseBuff> SelectedBuffs => selectedBuffs;
        
        private int pendingLevelUps = 0;

        private Dictionary<string, BuffData> buffDict = new Dictionary<string, BuffData>();
        private static readonly Dictionary<Rarity, List<Rarity>> RarityFallback = new()
        {
            { Rarity.Common, new List<Rarity> { Rarity.Common, Rarity.Rare, Rarity.Epic, Rarity.Legend } },
            { Rarity.Rare, new List<Rarity> { Rarity.Rare, Rarity.Common, Rarity.Epic, Rarity.Legend } },
            { Rarity.Epic, new List<Rarity> { Rarity.Epic, Rarity.Rare, Rarity.Common, Rarity.Legend } },
            { Rarity.Legend, new List<Rarity> { Rarity.Legend, Rarity.Epic, Rarity.Rare, Rarity.Common } }
        };

        private void Awake()
        {
            base.Awake();
            InitLevel();
        }

        public void InitLevel()
        {
            currentLevel = 0;
            currentExp = 0;
            InitBuff();
            UpdateLevelUI();
        }

        public void InitBuff()
        {
            //buffContext.CreatePoolBuff(BattleGameManager.Instance.charController.CharacterMovement.snakeParts);
            buffContext.CreatePoolBuff();
        }

        public void GainExp(GeneralityType enemyName, float gainScaling = 1f)
        {
            Debug.Log("player gain exp on enemy dead");
            var exp = levelBattleData.enemyExpRewardData[enemyName];
            currentExp += Mathf.RoundToInt(exp * gainScaling);
            //CheckUpLevel();
            UpdateLevelUI();
        }

        public void GainExp(int value, float gainScaling = 1f)
        {
            currentExp += Mathf.RoundToInt(value * gainScaling);
            CheckUpLevel();
            UpdateLevelUI();
        }

        //public void ApplyBuffForNewChar(CharacterPartController part)
        //{
        //    List<CharacterPartController> chars = new List<CharacterPartController>();
        //    chars.Add(part);
            
        //    foreach (var buffValue in buffDict.Values)
        //    {
        //        BuffContext context = new BuffContext(chars, buffValue);
        //        buffValue.buff.InitBuff(context);
        //    }
        //}

        public void CheckUpLevel()
        {
            if (waitingForUpgrade) return;
            if (levelBattleData.levelExpData.TryGetValue(currentLevel, out var expNeed) && currentExp >= expNeed)
            {
                ShowNextLevelUp();
            }
        }

        public void ShowNextLevelUp()
        {
            if (waitingForUpgrade) return;

            List<BuffData> listBuff = GetBuff();
            if (listBuff == null || listBuff.Count == 0) return;

            if (levelBattleData.levelExpData.TryGetValue(currentLevel, out var expNeed))
            {
                waitingForUpgrade = true;
                Time.timeScale = 0;
                
                //currentExp -= expNeed;
                currentLevel++;
                player.joystick.gameObject.SetActive(false);
                HUDSystem.Instance.Show<PanelLevelUp>();
                var _panelLevelUp = HUDSystem.Instance.GetActivePanel<PanelLevelUp>();

                _panelLevelUp.Init(this);
                _panelLevelUp.gameObject.SetActive(true);

                _panelLevelUp.ShowStatUI((buff) =>
                {
                    Time.timeScale = 1;
                    waitingForUpgrade = false;

                    if (buff != null)
                    {
                        if (buffDict.TryGetValue(buff.buff.Name, out var existingBuff))
                        {
                            BuffData newBuffData = new BuffData()
                            {
                                buffLevel = existingBuff.buffLevel,
                                buff = existingBuff.buff
                            };

                            if (existingBuff.canUpgrade && existingBuff.buffLevel < existingBuff.buff.buffMaxLevel)
                            {
                                newBuffData.buffLevel++;
                                newBuffData.canUpgrade = true;
                            }

                            buffDict[buff.buff.Name] = newBuffData;
                        }
                        else
                        {
                            buffDict.Add(buff.buff.Name, buff);
                        }

                        //BuffContext context = new BuffContext(
                        //    BattleGameManager.Instance.charController.CharacterMovement.snakeParts,
                        //    buff
                        //);
                        BuffContext context = new BuffContext(buff);

                        buff.buff.InitBuff(context, player);
                    }

                    UpdateLevelUI();
                    StartCoroutine(DelayCheckUpLevel());
                    HUDSystem.Instance.HideAll();
                });
            }
        }

        private IEnumerator DelayCheckUpLevel()
        {
            yield return new WaitForSecondsRealtime(0.05f);
            CheckUpLevel();
        }

        public void UpdateLevelUI()
        {
            levelBattleData.levelExpData.TryGetValue(currentLevel, out var expNeed);
            if (fillBar != null) fillBar.fillAmount = (float)currentExp / expNeed;
            if (levelText != null) levelText.text = $"Level: <color=#FFD000>{currentLevel}</color>";
        }
        
        public Rarity GetRandomRarity()
        {
            System.Random rnd = new();
            int roll = rnd.Next(0, 100); // random 0 -> 99

            if (roll < 40) return Rarity.Common;      // 0 - 39  => 40%
            else if (roll < 70) return Rarity.Rare;   // 40 - 69 => 30%
            else if (roll < 90) return Rarity.Epic;   // 70 - 89 => 20%
            else return Rarity.Legend;                // 90 - 99 => 10%
        }


        public List<BuffData> GetBuff()
        {
            System.Random rnd = new();
            buffDatas.Clear();

            //Random rarity mục tiêu
            // Array rarities = Enum.GetValues(typeof(Rarity));
            Rarity randomRarity = GetRandomRarity();

            //Lấy danh sách fallback ưu tiên
            var priorityList = RarityFallback[randomRarity];

            //Duyệt theo thứ tự fallback
            foreach (var rarity in priorityList)
            {
                var buffsByRarity = buffContext.PoolsBuff
                    .Where(b => b.rarity == rarity)
                    .OrderBy(x => rnd.Next()) // Shuffle
                    .ToList();

                List<BuffData> tempBuffs = new();

                foreach (var buff in buffsByRarity)
                {
                    if (tempBuffs.Count >= 3) break;

                    if (buffDict.TryGetValue(buff.Name, out var existingBuff))
                    {
                        if (!existingBuff.buff.canUpgrade) continue;

                        if (existingBuff.buffLevel < existingBuff.buff.buffMaxLevel)
                        {
                            tempBuffs.Add(new BuffData()
                            {
                                buffLevel = existingBuff.buffLevel + 1,
                                canUpgrade = existingBuff.canUpgrade,
                                buff = existingBuff.buff
                            });
                        }
                    }
                    else
                    {
                        tempBuffs.Add(new BuffData()
                        {
                            buffLevel = 1,
                            canUpgrade = buff.canUpgrade,
                            buff = buff
                        });
                    }
                }

                //// Nếu rarity này có ít nhất 1 buff khả dụng -> chọn và dừng
                //if (tempBuffs.Count > 0)
                //{
                //    buffDatas.AddRange(tempBuffs);
                //    break;
                //}

                // Logic cho việc lấy các skill có rarity thấp hơn để bù vào
                if (tempBuffs.Count > 0)
                {
                    foreach (var buff in tempBuffs)
                    {
                        // Nếu đã đủ 3 buff thì dừng
                        if (buffDatas.Count >= 3)
                            break;

                        buffDatas.Add(buff);
                    }
                }

            }

            return buffDatas;
        }

        public List<Sprite> GetAllBuffSprite(Rarity rarity)
        {
            var buffsByRarity = buffContext.PoolsBuff
                .Where(b => b.rarity == rarity)
                .ToList();
            var tempBuffs = new List<Sprite>();
            foreach (var buff in buffsByRarity)
            {
                tempBuffs.Add(buff.skillIcon);
            }
            return tempBuffs;
        }

        protected override void OnAwake()
        {
            //throw new System.NotImplementedException();
        }
        public void AddSelectedBuff(int lv,BaseBuff buff)
        {
            if (!selectedBuffs.Contains(buff))
                selectedBuffs.Add(buff);
            HUDSystem.Instance.GetActivePanel<InGamePanel>()?.AddSkillUI(lv,buff);
        }
    }

    public class BuffData
    {
        public int buffLevel = 1;
        public bool canUpgrade = false;
        public BaseBuff buff;
    }
}

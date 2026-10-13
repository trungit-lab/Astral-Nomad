using AYellowpaper.SerializedCollections;
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Solar
{
    public class BaseBuff : ScriptableObject
    {
        public string id = "UnknownId";
        public string Name = "UnknownBuff";
        public BuffTarget target = BuffTarget.All;
        public CharacterType characterName = CharacterType.Asteroid;
        public Rarity rarity = Rarity.Common;
        public int buffMaxLevel = 1;
        public bool canUpgrade = false;
        public Sprite charIcon;
        public Sprite skillIcon;

        public LevelConfigDict LevelConfig = new();

        protected BuffContext _context;
        //protected List<CharacterPartController> _users = new();

        public void InitBuff(BuffContext context, Player player)
        {
            _context = context;
            //_users = context.character;

            //if (_users == null || _users.Count <= 0) return;
            ApplyBuff(player);
        }

        private void ApplyBuff(Player player)
        {
            switch (target)
            {
                case BuffTarget.All:
                    ApplyForAll(player);
                    break;
                case BuffTarget.AOE:
                    ApplyForAOE();
                    break;
                case BuffTarget.Range:
                    ApplyForRange();
                    break;
                case BuffTarget.LowestHealth:
                    ApplyForLowestHealthCharacter();
                    break;
                case BuffTarget.HighestHealth:
                    ApplyForHighestHealthCharacter();
                    break;
                case BuffTarget.HighestPower:
                    ApplyForHighestPowerCharacter();
                    break;
                case BuffTarget.RandomCharater:
                    ApplyForRandomCharacter();
                    break;
                case BuffTarget.Character:
                    ApplyForCharacter();
                    break;
            }
        }

        private void ApplyForAll(Player player)
        {
            //foreach (var user in _users)
            //{
            //    OnBuffTrigger(user);
            //}
            OnBuffTrigger(player);
        }

        private void ApplyForAOE()
        {
            //var _userAccepts = _users.Where(c => c.SkillType == SkillType.AOE).Select(c => c).ToList();
            //foreach (var user in _userAccepts)
            //{
            //    OnBuffTrigger(user);
            //}
        }

        private void ApplyForRange()
        {
            //var _userAccepts = _users.Where(c => c.SkillType == SkillType.Range).Select(c => c).ToList();
            //foreach (var user in _userAccepts)
            //{
            //    OnBuffTrigger(user);
            //}
        }

        private void ApplyForLowestHealthCharacter()
        {
            //var _userAccepts = _users.OrderBy(c => c.FinalStats.maxHp).FirstOrDefault();
            //if(_userAccepts != null)
            //{
            //    OnBuffTrigger(_userAccepts);
            //}
        }

        private void ApplyForHighestHealthCharacter()
        {
            //var _userAccepts = _users.OrderByDescending(c => c.FinalStats.maxHp).FirstOrDefault();
            //if (_userAccepts != null)
            //{
            //    OnBuffTrigger(_userAccepts);
            //}
        }

        private void ApplyForHighestPowerCharacter()
        {

        }

        private void ApplyForRandomCharacter()
        {
            //var userNum = UnityEngine.Random.Range(0, _users.Count);
            //OnBuffTrigger(_users[userNum]);
        }

        private void ApplyForCharacter()
        {
            //var _userAccepts = _users.Where(c => c.CharacterName == characterName).Select(c => c).ToList();
            //foreach (var user in _userAccepts)
            //{
            //    OnBuffTrigger(user);
            //}
        }

        //protected virtual void OnBuffTrigger(CharacterPartController target) { }
        protected virtual void OnBuffTrigger(Player player) { }
        public virtual bool IsMeetCondition() { return true; }
    }

    [Serializable]
    public class LevelConfigDict: SerializedDictionary<int, LevelBuffData> { }

    [Serializable]
    public class LevelBuffData
    {
        public int buffValue;
        public string buffDescription;
    }
}

using AYellowpaper.SerializedCollections;
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Solar
{
    public class BuffDataContext : MonoBehaviour
    {
        public List<BaseBuff> buffForAll = new();

        private List<BaseBuff> poolsBuff = new();

        public List<BaseBuff> PoolsBuff => poolsBuff;

        //public void CreatePoolBuff(List<CharacterPartController> users)
        public void CreatePoolBuff()
        {
            poolsBuff.Clear();
            var added = new HashSet<BaseBuff>();

            void AddUniqueBuffs(IEnumerable<BaseBuff> buffs)
            {
                if (buffs == null) return;
                foreach (var buff in buffs)
                {
                    if (buff == null) continue;
                    if (added.Add(buff) && buff.IsMeetCondition())
                        poolsBuff.Add(buff);
                }
            }

            AddUniqueBuffs(buffForAll);

            //if (users.Any(u => u.SkillType == SkillType.AOE))
            //    AddUniqueBuffs(buffForAOE);

            //if (users.Any(u => u.SkillType == SkillType.Range))
            //    AddUniqueBuffs(buffForRange);

            //foreach (var user in users)
            //{
            //    if (buffForCharacter.TryGetValue(user.CharacterName, out var listBuff))
            //        AddUniqueBuffs(listBuff.buffs);
            //}
        }
    }

    [Serializable]
    public class CharBuffDict : SerializedDictionary<CharacterType, CharBuffList> { }

    [Serializable]
    public class CharBuffList
    {
        public List<BaseBuff> buffs = new(); 
    }
}

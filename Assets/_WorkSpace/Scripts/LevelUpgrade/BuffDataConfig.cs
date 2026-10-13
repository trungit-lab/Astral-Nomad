using AYellowpaper.SerializedCollections;
using System;
using System.Collections.Generic;
using UnityEngine;

namespace Solar
{
    [CreateAssetMenu(fileName = "BuffData", menuName = "Buff/Data")]
    public class BuffDataConfig : ScriptableObject
    {
        public BuffDataDict buffData;
    }

    public class BuffDataDict : SerializedDictionary<string, List<BuffData>> {}

    //[Serializable]
    //public class BuffData
    //{
    //    public int buffLevel = 1;
    //    public int buffValue = 10;
    //}
}

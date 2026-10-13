using ByteBrewSDK;
using Skybull;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace DangerDungeon
{
    public class ByteBrewAnalystic : MonoBehaviour, IAnalyticSender
    {
        public IEnumerator Start()
        {
            AnalyticService.AddSender(this);
            yield return new WaitForSeconds(1f);
            ByteBrew.InitializeByteBrew();
        }

        public void OnSendEvent(string evtName, Dictionary<string, string> evtParams)
        {
            ByteBrew.NewCustomEvent(evtName, evtParams);
        }
    }
}

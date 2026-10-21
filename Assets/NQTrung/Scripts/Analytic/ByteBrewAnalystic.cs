
using NQTrung;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace DangerDungeon
{
    public class ByteBrewAnalystic : MonoBehaviour, IAnalyticSender
    {
        public IEnumerator Start()
        {
            // Temporarily disabled: do not register or initialize remote analytics.
            // AnalyticService.AddSender(this);
            // yield return new WaitForSeconds(1f);
            // ByteBrew.InitializeByteBrew();
            yield break;
        }

        public void OnSendEvent(string evtName, Dictionary<string, string> evtParams)
        {
            // Temporarily disabled: do not send events while the SDK is not initialized.
            // ByteBrew.NewCustomEvent(evtName, evtParams);
        }
    }
}

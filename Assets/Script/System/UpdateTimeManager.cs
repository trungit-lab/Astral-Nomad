
using UnityEngine;

namespace Solar
{
    public class UpdateTimeManager : SingletonMonoDontDestroy<UpdateTimeManager>
    {

        protected override void Awake()
        {
            base.Awake();
            UpdateTimeExt.Init(this);
        }
        private void OnApplicationPause(bool pause)
        {
            UpdateTimeExt.OnApplicationPause(pause);
        }
    }
}

using System.Collections.Generic;
using UnityEngine;

namespace Solar
{
    public class BuffContext 
    {
        //public List<CharacterPartController> character;
        public BuffData buffData;

        //public BuffContext(List<CharacterPartController> character, BuffData buffData)
        //{
        //    this.character = character;
        //    this.buffData = buffData;
        //}
        
        public BuffContext(BuffData buffData)
        {
            //this.character = character;
            this.buffData = buffData;
        }
    }
}

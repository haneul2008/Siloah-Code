using Code.Entities;
using Code.Souls.Core;
using UnityEngine;

namespace Code.ETC
{
    public class Dummy : Entity
    {
        protected override void HandleStopBound()
        {
            
        }

        public override bool CheckIsAirborne()
        {
            return false;
        }

        public override SoulType GetSoulType() => SoulType.NONE;
    }
}
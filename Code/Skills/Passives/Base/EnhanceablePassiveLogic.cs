using Code.Skills.Core;

namespace Code.Skills.Passives.Base
{
    public abstract class EnhanceablePassiveLogic : PassiveLogic, IEnhanceable
    {
        public abstract void Enhance(float enhancementMultiplier);

        public abstract void Rollback();
    }
}
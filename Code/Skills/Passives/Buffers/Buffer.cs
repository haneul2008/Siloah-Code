using Code.Modules;
using Code.Skills.Core;

namespace Code.Skills.Passives.Buffers
{
    public abstract class Buffer : IEnhanceable
    {
        protected ModuleOwner _owner;

        public virtual void Initialize(ModuleOwner owner)
        {
            _owner = owner;
        }
        
        public abstract void Enhance(float enhancementMultiplier);

        public abstract void Rollback();
    }
}
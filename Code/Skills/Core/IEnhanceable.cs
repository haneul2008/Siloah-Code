namespace Code.Skills.Core
{
    public interface IEnhanceable
    {
        public void Enhance(float enhancementMultiplier);
        public void Rollback();
    }
}
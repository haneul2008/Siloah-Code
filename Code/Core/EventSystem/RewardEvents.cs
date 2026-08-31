using Code.RewardSystem.Datas;

namespace EventSystem
{
    public static class RewardEvents
    {
        public static readonly RewardGrantRequestEvent RewardGrantRequestEvent = new RewardGrantRequestEvent();
    }
    
    public class RewardGrantRequestEvent : GameEvent
    {
        public RewardDataSO rewardData;
        
        public RewardGrantRequestEvent Initializer(RewardDataSO rewardData)
        {
            this.rewardData = rewardData;
            return this;
        }
    }
}

using Code.Enemies.Core;
using Code.Modules;
using UnityEngine;

namespace EventSystem
{
    public static class StatusEvents
    {
        public static BurnGaugeEvent BurnGaugeEvent = new BurnGaugeEvent();
        public static BurnGaugeHideEvent BurnGaugeHideEvent = new BurnGaugeHideEvent();
        public static FireChallengeGaugeEvent FireChallengeGaugeEvent = new FireChallengeGaugeEvent();
        public static FireChallengeGaugeHideEvent FireChallengeGaugeHideEvent = new FireChallengeGaugeHideEvent();
    }

    public class BurnGaugeEvent : GameEvent
    {
        public int MaxBurnGauge;
        public int CurrentBurnGauge;
        public ModuleOwner TargetOwner;
        public Transform TargetTrm;
        public Vector2 Offset;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="current">현재 콤보 수</param>
        /// <param name="max">최대 콤보 수</param>
        /// <param name="followTarget">UI가 따라가야할 타겟인데 UI 있어야 할 자리에 빈 Transform 만들어서 넘겨주면 좋을 듯</param>
        /// <param name="offsetX">UI가 타겟으로 부터 얼마정도 떨어져서 다닐지 (따로 Transform 만들어줬으면 값 안 넣어도 됨)</param>
        /// <param name="offsetY">UI가 타겟으로 부터 얼마정도 떨어져서 다닐지 (따로 Transform 만들어줬으면 값 안 넣어도 됨)</param>
        /// <returns></returns>
        public BurnGaugeEvent Initializer(int current, int max, ModuleOwner target, Transform followTarget, float offsetX = 0,
            float offsetY = 0)
        {
            CurrentBurnGauge = current;
            MaxBurnGauge = max;
            TargetOwner = target;
            TargetTrm = followTarget;
            Offset = new Vector2(offsetX, offsetY);
            return this;
        }
    }

    public class BurnGaugeHideEvent : GameEvent
    {
        public ModuleOwner Target;

        public BurnGaugeHideEvent Initializer(ModuleOwner followTarget)
        {
            Target = followTarget;
            return this;
        }
    }

    public class FireChallengeGaugeEvent : GameEvent
    {
        public int MaxBurnGauge;
        public int CurrentBurnGauge;
        public ModuleOwner TargetOwner;
        public Transform TargetTrm;
        public Vector2 Offset;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="current">현재 에너지 수</param>
        /// <param name="max">최대 에너지 수</param>
        /// <param name="followTarget">UI가 따라가야할 타겟인데 UI 있어야 할 자리에 빈 Transform 만들어서 넘겨주면 좋을 듯</param>
        /// <param name="offsetX">UI가 타겟으로 부터 얼마정도 떨어져서 다닐지 (따로 Transform 만들어줬으면 값 안 넣어도 됨)</param>
        /// <param name="offsetY">UI가 타겟으로 부터 얼마정도 떨어져서 다닐지 (따로 Transform 만들어줬으면 값 안 넣어도 됨)</param>
        /// <returns></returns>
        public FireChallengeGaugeEvent Initializer(int current, int max, ModuleOwner target, Transform followTarget, float offsetX = 0,
            float offsetY = 0)
        {
            CurrentBurnGauge = current;
            MaxBurnGauge = max;
            TargetOwner = target;
            TargetTrm = followTarget;
            Offset = new Vector2(offsetX, offsetY);
            return this;
        }
    }

    public class FireChallengeGaugeHideEvent : GameEvent
    {
        public ModuleOwner Target;

        public FireChallengeGaugeHideEvent Initializer(ModuleOwner followTarget)
        {
            Target = followTarget;
            return this;
        }
    }
}
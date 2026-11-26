using Code.Skills.Core;
using UnityEngine;
using UnityEngine.UI;

namespace Code.UI.InGame.SkillItems
{
    public abstract class SkillItem : MonoBehaviour
    {
        // [SerializeField] protected Image icon;
        [SerializeField] protected SkillKeyType targetType;
        public SkillKeyType TargetType => targetType;
        public SkillKeyMatchData SkillData { get; private set; }
        
        public virtual void SetSkill(SkillKeyMatchData skillData)
        {
            if (skillData == null || skillData.skillData == null)
            {
                SetEmpty(true);
                return;
            }

            SetEmpty(false);
            SkillData = skillData;
            // icon.sprite = skillData.skillData.Icon;
        }

        protected abstract void SetEmpty(bool empty);
    }
}
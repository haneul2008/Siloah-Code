using System.Collections;
using Code.Detectors;
using Code.Modules;
using Code.Statuses;
using UnityEngine;
using UnityEngine.Serialization;

namespace Code.Skills.PlayerSkills.DashSkills
{
    public class StatusApplyDashSkill : DashSkill
    {
        [SerializeField] private StatusApplyCaster statusApplyCaster;
        
        [SerializeField] private StatusPayLoad statusPayLoad;

        protected override IEnumerator DashCoroutine()
        {
            statusApplyCaster.Clear();
            return base.DashCoroutine();
        }

        protected override void ApplySkillEffect()
        {
            base.ApplySkillEffect();
            
            statusApplyCaster.CastHandler(statusPayLoad);
        }
    }
}
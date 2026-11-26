using System.Collections;
using UnityEngine;

namespace Assets.Code.Skills.ActiveSkills.UltimateSkills.WaterField.ScaldFieldSkills
{
    public class ScaldFieldSkill : WaterFieldSkill
    {
        protected override void ExecuteSkill()
        {
            base.ExecuteSkill();

            _field.transform.SetParent(_entity.transform);
        }
    }
}
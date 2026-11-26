using Code.Contexts.Summons;
using Code.Modules;
using Code.Skills.Core;
using System.Collections;
using UnityEngine;

namespace Assets.Code.Skills.ActiveSkills.UltimateSkills.WaterField
{
    public class WaterFieldSkill : ActiveSkill<WaterFieldSkillDataSO>
    {
        protected WaterField _field;

        protected override void ExecuteSkill()
        {
            _field = Instantiate(_castedData.fieldPrefab).GetComponent<WaterField>();
            SkillSummonContext summonContext = GetSummonContext(transform.position, Vector3.zero, null);
            _field.SetUp(summonContext);

            DoEndSkill(_castedData.duration, () =>
            {
                _field.Release();
                _field = null;
            });
        }

        public override void UnEquip(ModuleOwner target)
        {
            base.UnEquip(target);

            _field?.Release();
        }
    }
}

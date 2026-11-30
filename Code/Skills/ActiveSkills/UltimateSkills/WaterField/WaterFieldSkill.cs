using Code.Contexts.Summons;
using Code.Modules;
using Code.Skills.Core;
using System.Collections;
using UnityEngine;
using DependencyInjection.Runtime;
using DependencyInjection.Runtime.Extensions;

namespace Assets.Code.Skills.ActiveSkills.UltimateSkills.WaterField
{
    public class WaterFieldSkill : ActiveSkill<WaterFieldSkillDataSO>
    {
        [Inject] private Injector _injector;

        protected WaterField _field;

        protected override void ExecuteSkill()
        {
            GameObject prefab = _castedData.fieldPrefab;
            GameObject instance = InjectorExtensions.HasInjectionTargets(prefab)
                ? _injector.Instantiate(prefab)
                : Instantiate(prefab);
            _field = instance.GetComponent<WaterField>();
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

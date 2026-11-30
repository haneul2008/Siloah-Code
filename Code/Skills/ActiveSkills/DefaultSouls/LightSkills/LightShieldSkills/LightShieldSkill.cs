using DependencyInjection.Runtime;
using DependencyInjection.Runtime.Extensions;
using Code.Contexts.Combats;
using Code.Contexts.Summons;
using Code.Skills.Core;
using UnityEngine;

namespace Code.Skills.ActiveSkills.DefaultSouls.LightSkills.LightShieldSkills
{
    public class LightShieldSkill : ActiveSkill<LightShieldSKillDataSO>
    {
        [Inject] private Injector _injector;

        [SerializeField] private Transform shieldSpawnTrm;

        protected override void ExecuteSkill()
        {
            GameObject instance = _injector.Instantiate(_castedData.shieldPrefab);
            LightShield shield = instance.GetComponent<LightShield>();
            
            DamageContext dmgContext = CalculateDamage(_castedData.attackData, shield, out _);
            SkillSummonContext summonContext = GetSummonContext(shieldSpawnTrm.position, Vector3.zero, dmgContext);
            shield.SetUp(summonContext);
            
            float duration = _castedData.shieldUnfoldDuration + _castedData.moveDuration;
            DoEndSkill(duration);
        }
    }
}
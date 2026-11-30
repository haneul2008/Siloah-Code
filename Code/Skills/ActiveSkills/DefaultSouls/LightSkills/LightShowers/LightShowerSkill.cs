using DependencyInjection.Runtime;
using DependencyInjection.Runtime.Extensions;
using Code.Contexts.Combats;
using Code.Contexts.Summons;
using Code.Skills.Core;
using Code.Summons.Base;
using UnityEngine;

namespace Code.Skills.ActiveSkills.DefaultSouls.LightSkills.LightShowers
{
    public class LightShowerSkill : ActiveSkill<LightShowerDataSO>
    {
        [Inject] private Injector _injector;

        [SerializeField] private Transform showerTrm;

        protected override void ExecuteSkill()
        {
            GameObject showerObj = _injector.Instantiate(_castedData.lightShowerPrefab);
            LightShower shower =  showerObj.GetComponent<LightShower>();
            DamageContext dmgContext = CalculateDamage(_castedData.meteorAttackData, null, out _);
            SkillSummonContext summonContext = GetSummonContext(showerTrm.position, Vector3.zero, dmgContext);
            shower.SetUp(summonContext);
            shower.OnReleaseEvent.AddListener(HandleRelease);
        }

        private void HandleRelease(Summon<SkillSummonContext> shower)
        {
            shower.OnReleaseEvent.RemoveListener(HandleRelease);
            OnSkillEndEvent?.Invoke(this);
        }
    }
}
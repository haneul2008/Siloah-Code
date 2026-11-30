using Code.Contexts.Combats;
using Code.Contexts.Summons;
using Code.Skills.Core;
using Code.Summons.Base;
using UnityEngine;
using DependencyInjection.Runtime;
using DependencyInjection.Runtime.Extensions;

namespace Code.Skills.ActiveSkills.DefaultSouls.DarknessSkills.BlackHoleSkills
{
    public class BlackHoleSkill : ActiveSkill<BlackHoleSkillDataSO>
    {
        [Inject] private Injector _injector;

        [SerializeField] private Transform spawnTrm;
        
        protected override void ExecuteSkill()
        {
            GameObject instance = _injector.Instantiate(_castedData.blackHolePrefab);
            BlackHole blackHole = instance.GetComponent<BlackHole>();
            DamageContext dmgContext = CalculateDamage(_castedData.pullAttackData, blackHole, out _);
            SkillSummonContext summonContext = GetSummonContext(spawnTrm.position, Vector3.zero, dmgContext);
            blackHole.SetUp(summonContext);
            blackHole.OnReleaseEvent.AddListener(HandleBlackHoleReleased);
        }

        private void HandleBlackHoleReleased(Summon<SkillSummonContext> blackHole)
        {
            blackHole.OnReleaseEvent.RemoveListener(HandleBlackHoleReleased);
            OnSkillEndEvent?.Invoke(this);
        }
    }
}
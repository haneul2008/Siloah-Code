using Code.Contexts.Combats;
using Code.Contexts.Summons;
using Code.Modules;
using Code.Skills.Core;
using Code.Summons.Base;
using DG.Tweening;
using UnityEngine;
using DependencyInjection.Runtime;
using DependencyInjection.Runtime.Extensions;

namespace Code.Skills.ActiveSkills.FireSouls.FlameShieldSkills
{
    public class FlameShieldSkill : ActiveSkill<FlameShieldSkillDataSO>
    {
        [Inject] private Injector _injector;

        private FlameShield _shield;
        
        protected override void ExecuteSkill()
        {
            GameObject instance = _injector.Instantiate(_castedData.shieldPrefab, transform);
            _shield = instance.GetComponent<FlameShield>();

            SkillSummonContext context = GetSummonContext(transform.position, transform.eulerAngles, null);
            _shield.SetUp(context);
            _shield.OnReleaseEvent.AddListener(HandleShieldRelease);
            
            DoEndSkill(_castedData.shieldDuration, Release);
        }

        public override void UnEquip(ModuleOwner target)
        {
            base.UnEquip(target);
            
            Release();
        }

        public override void Switch(bool isActive)
        {
            if (isActive) return;
            if (!IsUsing && _shield == null) return;

            _endTween?.Kill();
            _endTween = null;

            if (IsUsing)
                OnSkillEndEvent?.Invoke(this);

            Release();
        }

        private void HandleShieldRelease(Summon<SkillSummonContext> _) => _shield = null;

        private void Release()
        {
            if(_shield == null) return;
            
            _shield.OnReleaseEvent.RemoveListener(HandleShieldRelease);
            _shield.ExpireShield();
            _shield = null;
        }
    }
}

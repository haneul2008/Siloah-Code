using Code.Combat.Attacks;
using Code.Contexts.Combats;
using Code.Detectors;
using Code.Entities.Modules;
using Code.Modules;
using Code.Skills.Core;
using Code.Utility.Properties.Shaders;
using UnityEngine;
using UnityEngine.Events;

namespace Code.Skills.ActiveSkills.DefaultSouls
{
    //폐기 예정
    public class StrongPaunchSkill : Skill<StrongPaunchSkillDataSO>
    {
        public UnityEvent OnAttackEvent;
        public UnityEvent OnAttackSuccessEvent;
        
        [SerializeField] private DamageCaster damageCaster;

        private EntityAnimatorTrigger _ownerAnimTrigger;
        private ShaderPropertyModule shaderPropertyModule;
        private EntityRenderer _ownerRenderer;
        private EntityMovement _ownerMovement;
        private Color _originColor;
        private IAttackable _attackable;

        public override void InitializeSkill(ModuleOwner owner, SkillDataSO skillData)
        {
            base.InitializeSkill(owner, skillData);
            
            _ownerAnimTrigger = owner.GetModule<EntityAnimatorTrigger>();
            shaderPropertyModule = owner.GetModule<ShaderPropertyModule>();
            _ownerRenderer = owner.GetModule<EntityRenderer>();
            _ownerMovement = owner.GetModule<EntityMovement>();
            
            _attackable = owner as IAttackable;
            Debug.Assert(_attackable != null, $"Owner is not attackable : {owner}");
        }

        protected override void ExecuteSkill()
        {
            _ownerMovement.CanManualMove = false;
            damageCaster.StartCasting();
            
            _originColor = shaderPropertyModule.GetValue<Color>(_castedData.emissionProperty);
            shaderPropertyModule.SetValue(_castedData.emissionProperty, _castedData.emissionColor);
            
            _ownerAnimTrigger.OnAttackTrigger += HandleAttackTrigger;
            _ownerAnimTrigger.OnAnimationEndTrigger += HandleAnimationEnd;
        }

        private void HandleAttackTrigger()
        {
            int xDir = _ownerRenderer.IsFacingRight ? 1 : -1;
            Vector3 force = _castedData.attackData.startAttackForce;
            force.x *= xDir;
            
            _ownerMovement.StopMovement();
            _ownerMovement.AddForce(force);
            
            DamageContext context = CalculateDamage(_castedData.attackData, _attackable, out _);
            bool hitSuccess = damageCaster.CastDamage(_castedData.damageCasterData, context, out var hits) &&
                              hits.Count > 0;
            
            OnAttackEvent?.Invoke();
            if (hitSuccess)
                OnAttackSuccessEvent?.Invoke();
        }

        private void HandleAnimationEnd()
        {
            shaderPropertyModule.SetValue(_castedData.emissionProperty, _originColor);
            
            _ownerAnimTrigger.OnAttackTrigger -= HandleAttackTrigger;
            _ownerAnimTrigger.OnAnimationEndTrigger -= HandleAnimationEnd;
            
            _ownerMovement.CanManualMove = true;
            
            OnSkillEndEvent?.Invoke(this);
        }
    }
}

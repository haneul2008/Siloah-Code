using Code.Combat;
using Code.Contexts.Combats;
using Code.Skills.ActiveSkills.DefaultSouls.DarknessSkills.TeleportSkills;
using Code.Skills.Core;
using UnityEngine;

namespace Code.Skills.ActiveSkills.DefaultSouls.LightSkills.DivineTremorSkills
{
    public class DivineTremorSkill : ActiveSkill<DivineTremorSkillDataSO>
    {
        [SerializeField] private Transform tremorTrm;

        private BaseDamageObject _damageObject;
        
        protected override void ExecuteSkill()
        {
            GameObject instance = Instantiate(_castedData.damageObjectPrefab, tremorTrm.position, Quaternion.identity);
            _damageObject = instance.GetComponent<BaseDamageObject>();
            
            DamageContext dmgContext = CalculateDamage(_castedData.attackData, _damageObject, out _);
            
            _damageObject.SetUp(dmgContext);
            _damageObject.OnAttackSuccess.AddListener(HandleAttackSuccess);
            
            DoEndSkill(_castedData.duration, Release);
        }

        private void Release()
        {
            _damageObject.OnAttackSuccess.RemoveListener(HandleAttackSuccess);
            _damageObject?.Release();
            
            _damageObject = null;
        }

        private void HandleAttackSuccess() => ComboManager.Instance.AddCombo();
    }
}
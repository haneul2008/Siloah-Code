using Code.Contexts.Combats;
using Code.Contexts.Summons;
using Code.Skills.Core;
using DG.Tweening;
using UnityEngine;

namespace Code.Skills.ActiveSkills.WaterSouls.WaterLaserSkills
{
    public class WaterLaserSkill : ActiveSkill<WaterLaserSkillDataSO>
    {
        [SerializeField] private Transform summonTrm;

        private WaterLaser _laser;
        
        protected override void ExecuteSkill()
        {
            GameObject instance = Instantiate(_castedData.waterLaserPrefab);
            _laser = instance.GetComponent<WaterLaser>();

            DamageContext dmgContext = CalculateDamage(_castedData.attackData, _laser, out _);
            SkillSummonContext summonContext = GetSummonContext(summonTrm.position, transform.eulerAngles, dmgContext);
            
            _laser.SetUp(summonContext);
            DoEndSkill(_castedData.duration, Release);
        }

        private void Release()
        {
            _laser?.Release();
        }
    }
}
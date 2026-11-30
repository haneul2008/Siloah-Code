using System;
using System.Collections.Generic;
using Code.Contexts.Combats;
using Code.Contexts.Summons;
using Code.Detectors;
using Code.Effects;
using Code.Modules;
using Code.Skills.Core;
using Code.Summons.Base;
using DG.Tweening;
using UnityEngine;
using UnityEngine.Serialization;
using DependencyInjection.Runtime;
using DependencyInjection.Runtime.Extensions;

namespace Code.Skills.ActiveSkills.WaterSouls.WaveSkills
{
    public class WaveSkill : ActiveSkill<WaveSkillDataSO>
    {
        [Inject] private Injector _injector;

        [SerializeField] private Transform waveTrm;

        private Wave _wave;

        protected override void ExecuteSkill()
        {
            GameObject instance = _injector.Instantiate(_castedData.wavePrefab, waveTrm);
            _wave = instance.GetComponent<Wave>();
            
            DamageContext dmgContext = CalculateDamage(_castedData.attackData, _wave, out _);
            SkillSummonContext summonContext = GetSummonContext(waveTrm.position, transform.eulerAngles, dmgContext);
            
            _wave.SetUp(summonContext);
            DoEndSkill(_castedData.waveDuration, Release);
        }

        public override void CancelSkill()
        {
            base.CancelSkill();
            
            Release();
        }

        private void Release()
        {
            _wave?.Release();
        }
    }
}

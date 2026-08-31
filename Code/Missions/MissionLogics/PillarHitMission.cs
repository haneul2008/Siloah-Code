using System;
using Code.Combat;
using Code.Combat.Attacks;
using Code.Contexts.Combats;
using Code.Interactable.Destructibles;
using Code.Modules;
using UnityEngine;

namespace Code.Missions.MissionLogics
{
    [Serializable]
    public class PillarHitMission : MissionLogic
    {
        [SerializeField] private AttackDataSO targetAttack;
        [SerializeField] private int targetCount;

        private int _currentCount;
        
        public override void StartMission()
        {
            GameObject[] pillars = GameObject.FindGameObjectsWithTag("Pillar");

            foreach (GameObject pillar in pillars)
            {
                Destructible destructible = pillar.GetComponent<Destructible>();
                HealthModule health = destructible.GetModule<HealthModule>();
                
                destructible.OnDeadEvent.AddListener(HandlePillarDead);
                health.OnHitEvent.AddListener(HandlePillarHit);
            }
        }

        private void HandlePillarDead(Destructible pillar)
        {
            pillar.OnDeadEvent.RemoveListener(HandlePillarDead);
            
            HealthModule health = pillar.GetModule<HealthModule>();
            
            health.OnHitEvent.RemoveListener(HandlePillarHit);
        }

        private void HandlePillarHit(IDamageContext damageContext, int damage)
        {
            if(damageContext.AttackData != targetAttack) return;
            
            _currentCount = Mathf.Clamp(_currentCount + 1, 0, targetCount);
            ChangeProgress();
            
            if(_currentCount >= targetCount)
                ChangeState(MissionState.Success);
        }

        public override bool TryComplete() => _currentCount >= targetCount;
        
        public override string BindObjectiveDesc(string baseDesc) => string.Format(baseDesc, targetCount);

        public override string BindProgress(string baseDesc) => string.Format(baseDesc, _currentCount, targetCount);
    }
}
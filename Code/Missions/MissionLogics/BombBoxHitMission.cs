using System;
using System.Collections.Generic;
using Code.Combat;
using Code.Interactable.Destructibles;
using UnityEngine;

namespace Code.Missions.MissionLogics
{
    [Serializable]
    public class BombBoxHitMission : MissionLogic
    {
        [SerializeField] private int targetHit;
        
        private int _hitCount;
        
        public override void StartMission()
        {
            _hitCount = 0;
            
            BombBox[] bombBoxes = GameObject.FindObjectsByType<BombBox>(FindObjectsSortMode.None);

            foreach (BombBox bombBox in bombBoxes)
            {
                bombBox.OnExplosionEvent.AddListener(HandleExplosion);
            }
        }

        private void HandleExplosion(BombBox box, HashSet<IDamageable> hits)
        {
            box.OnExplosionEvent.RemoveListener(HandleExplosion);
            
            _hitCount = Mathf.Clamp(_hitCount + hits.Count, 0, targetHit);
            ChangeProgress();
            
            if(_hitCount >= targetHit)
                ChangeState(MissionState.Success);
        }

        public override bool TryComplete() => _hitCount >= targetHit;

        public override string BindObjectiveDesc(string baseDesc) => string.Format(baseDesc, targetHit);
        public override string BindProgress(string baseDesc) => string.Format(baseDesc, _hitCount, targetHit);
    }
}
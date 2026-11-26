using System.Collections.Generic;
using Code.Detectors;
using Code.Statuses;
using UnityEngine;

namespace Code.Enemies.Summon.Spawners
{
    public class PoisonGas : EnemySummon
    {
        [Header("Status")]
        [SerializeField] private StatusApplyCaster statusCaster;
        [SerializeField] private List<StatusPayLoad> applyStatusTypeList;

        [SerializeField] private float startDelay;
        [SerializeField] private float duration;
        
        private float _endTimer;
        
        private bool _isEndDuration;
        
        private void FixedUpdate()
        {
            if (_isEndDuration) return;

            _endTimer += Time.fixedDeltaTime;
            
            if (_endTimer >= duration)
            {
                _isEndDuration = true;
                Release();
                return;
            }

            // 콜라이더 개수/퇴장 순서와 관계없이 가스 생성 후 일정 시간부터 적용한다.
            if (_endTimer < startDelay) return;

            foreach (var status in applyStatusTypeList)
            {
                statusCaster.Clear();
                statusCaster.CastHandler(status);
            }
        }

        public override void ResetItem()
        {
            base.ResetItem();
            _isEndDuration = false;
            _endTimer = 0;
            statusCaster.Clear();
        }
    }
}

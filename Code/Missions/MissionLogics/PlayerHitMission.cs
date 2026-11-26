using Code.Entities;
using System;
using UnityEngine;

namespace Code.Missions.MissionLogics
{
    [Serializable]
    public class PlayerHitMission : MissionLogic
    {
        [SerializeField] private EntityFinderSO playerFinder;
        [SerializeField] private int hitLimit;

        private Entity _player;
        private int _currentHit;

        public override void StartMission()
        {
            _player = playerFinder.Target;
            _player.OnHitEvent.AddListener(HandleHitEvent);
        }

        public override void Release()
        {
            base.Release();

            _player.OnHitEvent.RemoveListener(HandleHitEvent);
        }

        private void HandleHitEvent(int _)
        {
            _currentHit++;

            ChangeProgress();

            if (_currentHit == hitLimit + 1)
                ChangeState(MissionState.Fail);
        }

        public override bool TryComplete() => _currentHit <= hitLimit;

        public override string BindObjectiveDesc(string baseDesc) => string.Format(baseDesc, hitLimit);

        public override string BindProgress(string baseDesc) => string.Format(baseDesc, _currentHit, hitLimit);
    }
}
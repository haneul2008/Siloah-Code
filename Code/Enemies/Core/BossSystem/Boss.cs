using Code.Battlefield;
using Code.Statuses;
using EventSystem;
using GondrLib.Dependencies;
using UnityEngine;

namespace Code.Enemies.Core.BossSystem
{
    public abstract class Boss : Enemy
    {
        [SerializeField] protected GameEventChannelSO combatChannel;  // 보스전 끝 날 떄 알려주려고
        [SerializeField] protected BossDataSO bossDataSO;

        [Inject] protected BattlefieldManager _battlefieldManager;
        
        public bool IsActiveAI { get; private set; }

        protected override void Awake()
        {
            base.Awake();
            
            Debug.Assert(bossDataSO != null, "bossDataSO is null");
            
            SetUpData(bossDataSO);
        }

        public override void DestroySelf()
        {
            Debug.Log("보스 사망이요");
        }

        public void ActiveAI() => IsActiveAI = true;
    }
}
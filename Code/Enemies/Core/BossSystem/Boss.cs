using Code.Battlefield;
using Code.Statuses;
using EventSystem;
using DependencyInjection.Runtime;
using System.Collections.Generic;
using UnityEngine;

namespace Code.Enemies.Core.BossSystem
{
    public abstract class Boss : Enemy
    {
        [SerializeField] protected GameEventChannelSO combatChannel;  // 보스전 끝 날 떄 알려주려고
        [SerializeField] protected GameEventChannelSO bossChannel;
        [SerializeField] protected BossDataSO bossDataSO;

        public IReadOnlyList<Enemy> CurrentBattleFieldEnemies => _battlefieldManager?.CurrentBattleFieldEnemies;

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

        [ContextMenu("ActiveAI")]
        public virtual void ActiveAI()
        {
            IsActiveAI = true;
            bossChannel.RaiseEvent(BossEvents.BossActiveEvent.Initializer(this));
        }
    }
}
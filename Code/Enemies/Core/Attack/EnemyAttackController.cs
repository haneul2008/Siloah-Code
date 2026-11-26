using System.Collections.Generic;
using Code.Combat;
using Code.Combat.Attacks;
using Code.Enemies.Core.Attack.Attacker;
using Code.Enemies.Core.Attack.AttackerData;
using Code.Enemies.Core.EnemyModules;
using Code.Entities.Modules;
using Code.Entities.StatSystem;
using Code.Modules;
using EventSystem;
using UnityEngine;

namespace Code.Enemies.Core.Attack
{
    public enum AttackerControlType
    {
        Start,
        AttackImmediately,
        End
    }

    public class EnemyAttackController : MonoBehaviour, IModule, IAfterInitModule, IEnemyDataSettable
    {
        [SerializeField] private StatSO damageStat;
        [SerializeField] private GameEventChannelSO feedbackChannel;
        
        private Dictionary<AttackerType, AbstractAttacker> _attackerDict;
        private List<AbstractAttackerDataSO> _attackerDataList;
        
        private EntityAnimatorTrigger _trigger;
        private AbstractAttacker _attacker;
        private DamageModule _damageModule;
        private EnemyMovement _movement;
        private EnemyRenderer _renderer;
        private Enemy _enemy;

        private int _attackIndex;
        
        public void Initialize(ModuleOwner owner)
        {
            _enemy = owner as Enemy;
            _trigger = owner.GetModule<EntityAnimatorTrigger>();
            _damageModule = owner.GetModule<DamageModule>();
            _movement = owner.GetModule<EnemyMovement>();
            _renderer = owner.GetModule<EnemyRenderer>();
            _attackerDict = new Dictionary<AttackerType, AbstractAttacker>();

            foreach (AbstractAttacker attacker in GetComponentsInChildren<AbstractAttacker>())
            {
                attacker.Initialize(_damageModule, _enemy, damageStat, feedbackChannel);       
                _attackerDict.Add(attacker.AttackerType, attacker);
            }
        }
        
        public void SetEnemyData(EnemyDataSO enemyData)
        {
            _attackerDataList = enemyData.attackerDataList;
            _attackIndex = 0;
        }
        
        public void AfterInitialize()
        {
            _trigger.OnAttackTrigger += HandleAttackTrigger;
        }

        private void OnDestroy()
        {
            _trigger.OnAttackTrigger -= HandleAttackTrigger;
        }

        public void HandleAttackTrigger()
        {
            if (_attackerDataList == null || _attackIndex < 0 || _attackIndex >= _attackerDataList.Count)
            {
                Debug.LogWarning($"Invalid attack index: {_attackIndex}, Count: {_attackerDataList?.Count ?? 0}", this);
                return;
            }

            AbstractAttackerDataSO attackerData = _attackerDataList[_attackIndex];

            if (SetUpAttacker(attackerData, out AbstractAttacker attacker) == false) return;
            
            // 실질적 공격
            attacker.AttackTriggered();
            if (attackerData.startAttackForce != Vector3.zero)
            {
                ApplyAttackMovement(attackerData.startAttackForce);
            }
        }

        // 지속되는 공격 방식일 경우에 사용하기 위해서 만듬
        public void StartAttack()
        {
            if (_attacker == null)
                return;

            _attacker.StartAttack();
        }

        // 지속되는 공격 방식일 경우에 사용하기 위해서 만듬
        public void EndAttack()
        {
            if (_attacker == null)
                return;
            
            _attacker.EndAttack();
            _attacker = null;
        }

        public void SelectAttackData(int idx)
        {
            _attackIndex = idx;

            //Start를 위해 미리 찾아놓기, 기존 BT 안해치려고 공격할때 찾는건 유지
            SetUpAttacker(_attackerDataList[_attackIndex], out _);
        }

        private bool SetUpAttacker(AbstractAttackerDataSO attackerData, out AbstractAttacker attacker)
        {
            attacker = null;
            if (attackerData == null)
            {
                Debug.LogError($"Attack data at index {_attackIndex} is missing for {_enemy?.name}.", this);
                return false;
            }

            // 어태커를 찾아오기
            if (_attackerDict.TryGetValue(attackerData.AttackerType, out attacker) == false)
            {
                Debug.LogWarning("Do not have attacker for type");
                return false;
            }

            // 만약에 이전 공격과 같은 형태의 공격이면 세팅 안하게 
            if (attacker.PrevAttackerData != attackerData)
                attacker.SetupAttacker(attackerData);

            _attacker = attacker;

            return true;
        }

        private void ApplyAttackMovement(Vector3 force)
        {
            Debug.Log("적 공격, 이동");
            
            float moveDirection = _renderer.IsFacingRight ? 1f : -1f;

            var movementVelocity = force;
            movementVelocity.x *= moveDirection;

            _movement.AddForce(movementVelocity);
        }
    }
}

using DependencyInjection.Runtime;
using Assets.Code.Enemies.Core.Attack.AttackerData;
using Code.Combat;
using Code.Enemies.Core;
using Code.Enemies.Core.Attack.Attacker;
using Code.Enemies.Core.Attack.AttackerData;
using Code.Enemies.Core.NormalEnemies;
using Code.Enemies.Core.Spawner;
using Code.Entities.Modules;
using Code.Entities.StatSystem;
using EventSystem;
using UnityEngine;

namespace Assets.Code.Enemies.Core.Attack.Attacker
{
    public class EnemySpawnAttacker : AbstractAttacker
    {
        [Inject] private EnemyManager _enemyManager;

        [SerializeField] private GameEventChannelSO combatChannel;

        private EntityRenderer _renderer;
        private EnemySpawnAttackerDataSO _spawnAttackerData;
        private int _currentIdx;

        public override void Initialize(DamageModule damageModule, Enemy enemy, StatSO damageStat, GameEventChannelSO feedbackChannel)
        {
            base.Initialize(damageModule, enemy, damageStat, feedbackChannel);

            _renderer = _enemy.GetModule<EntityRenderer>();
        }

        public override void SetupAttacker(AbstractAttackerDataSO attackerData)
        {
            base.SetupAttacker(attackerData);

            _spawnAttackerData = attackerData as EnemySpawnAttackerDataSO;
            Debug.Assert(_spawnAttackerData != null, "AttackerData is not EnemySpawnAttackerData");
        }

        public override void AttackTriggered()
        {
            SpawnEnemy();
            PlayEffect(_spawnAttackerData);
            Impulse(_spawnAttackerData);
        }

        private void SpawnEnemy()
        {
            MultipleEnemySpawnData multipleSpawnData = _spawnAttackerData.spawnDatas[_currentIdx];

            foreach (EnemySpawnData spawnData in multipleSpawnData.enemies)
            {
                Vector3 spawnPos = GetSpawnPos(_enemy.transform.position, multipleSpawnData.isFixed, spawnData);
                spawnData.SetPosition(spawnPos);

                NormalEnemy enemy = _enemyManager.SpawnEnemy(spawnData, spawnData.dir);

                combatChannel.RaiseEvent(CombatEvents.AddEnemyBattlefieldEvent.Initializer(enemy));
            }

            _currentIdx = (_currentIdx + 1) % _spawnAttackerData.spawnDatas.Count;
        }

        private Vector3 GetSpawnPos(Vector3 ownerPos, bool isFixed, in EnemySpawnData spawnData)
        {
            Vector3 spawnPos = spawnData.spawnPos;

            if (isFixed == false)
            {
                spawnPos.x = _renderer.IsFacingRight ? spawnPos.x : -spawnPos.x;
                spawnPos += ownerPos;
            }

            return spawnPos;
        }

        public override void StartAttack()
        {
        }

        public override void EndAttack()
        {

        }

#if UNITY_EDITOR
        [SerializeField] private EnemySpawnAttackerDataSO testAttackerData;
        [SerializeField] private int testIdx;

        private void OnDrawGizmos()
        {
            if (testAttackerData is null || testAttackerData.spawnDatas is null) return;

            _enemy = GetComponentInParent<Enemy>();
            _renderer = _enemy.GetComponentInChildren<EntityRenderer>();

            MultipleEnemySpawnData multipleSpawnData = testAttackerData.spawnDatas[testIdx];

            foreach (EnemySpawnData spawnData in multipleSpawnData.enemies)
            {
                Vector3 spawnPos = GetSpawnPos(transform.position, multipleSpawnData.isFixed, spawnData);
                Gizmos.color = Color.cyan;
                Gizmos.DrawSphere(spawnPos, 0.2f);
            }
        }
#endif
    }
}
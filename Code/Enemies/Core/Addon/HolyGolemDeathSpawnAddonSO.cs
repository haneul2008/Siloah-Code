using DependencyInjection.Runtime;
using Code.Combat;
using Code.Contexts.Summons;
using Code.Enemies.Summon;
using Code.Enemies.Summon.Spawners;
using GondrLib.ObjectPool.RunTime;
using UnityEngine;
using Work.Common.Core.GondrLib.ObjectPool.RunTime;

namespace Code.Enemies.Core.Addon
{
    [CreateAssetMenu(fileName = "HolyGolemDeathSpawnAddonSO",
        menuName = "SO/Enemy/Addon/HolyGolemDeathSpawnAddonSO")]
    public class HolyGolemDeathSpawnAddonSO : EnemyAddonSO
    {
        [Inject] private PoolManagerMono _poolManager;

        [SerializeField] private PoolItemSO summonItem;
        [SerializeField] private HolyGolemEnemySpawnSummonDataSo summonData;
        [SerializeField] private Vector3 leftSpawnOffset = new(-0.65f, 0.2f, 0f);
        [SerializeField] private Vector3 rightSpawnOffset = new(0.65f, 0.2f, 0f);

        private bool _hasSpawned;

        public override void ActiveAddon(Enemy owner)
        {
            base.ActiveAddon(owner);
            _hasSpawned = false;
        }

        public override void UpdateAddon()
        {
        }

        public override void Deactivate()
        {
            if (_hasSpawned || _owner == null || _owner.IsDeathSpawnSuppressed
                || summonItem == null || summonData == null)
                return;

            _hasSpawned = true;
            SpawnMiniGolem(leftSpawnOffset);
            SpawnMiniGolem(rightSpawnOffset);
        }

        private void SpawnMiniGolem(Vector3 offset)
        {
            EnemySummon summon = _poolManager.Pop<EnemySummon>(summonItem);
            Vector3 spawnPosition = _owner.transform.position + offset;
            SummonContext context = new SummonContext(_owner, spawnPosition, Vector3.zero);

            summon.SetUp(context);
            summon.SetEnemySummon(_owner, _owner.GetModule<DamageModule>(), null, summonData);
        }
    }
}

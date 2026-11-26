using Code.Enemies.Core.Addon;
using GondrLib.ObjectPool.RunTime;
using UnityEngine;
using Work.Common.Core.GondrLib.ObjectPool.RunTime;

namespace Code.Enemies.Summon.Spawners
{
    [CreateAssetMenu(fileName = "PoisonGasAddonSO", menuName = "SO/Enemy/Addon/PoisonGasAddonSO")]
    public class PoisonGasAddonSO : EnemyAddonSO
    {
        [SerializeField] private PoolItemSO summonItem;
        public override void UpdateAddon()
        {
            
        }

        public override void Deactivate()
        {
            EnemySummon summon = PoolManagerMono.Instance.Pop<EnemySummon>(summonItem);
            summon.transform.position = _owner.transform.position;
        }
    }
}
using Code.Skills.ActiveSkills.DefaultSouls.DarknessSkills.TeleportSkills;
using GondrLib.ObjectPool.RunTime;
using UnityEngine;

namespace Code.Combat
{
    //이것도 임시
    public class PoolingDamageObject : BaseDamageObject, IPoolable
    {
        [field: SerializeField] public PoolItemSO PoolItem { get; private set; }
        public GameObject GameObject => gameObject;

        private Pool _myPool;

        public void SetUpPool(Pool pool) => _myPool = pool;

        public void ResetItem()
        {
        }

        public override void Release()
        {
            _myPool.Push(this);
        }
    }
}
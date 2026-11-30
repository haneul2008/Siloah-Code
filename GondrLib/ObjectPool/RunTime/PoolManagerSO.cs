using System.Collections.Generic;
using DependencyInjection.Runtime;
using UnityEngine;

namespace GondrLib.ObjectPool.RunTime
{
    [CreateAssetMenu(fileName = "PoolManager", menuName = "SO/Pool/Manager", order = 0)]
    [Provide(typeof(PoolManagerSO))]
    public class PoolManagerSO : ScriptableObject
    {
        public List<PoolItemSO> itemList = new();
    }
}

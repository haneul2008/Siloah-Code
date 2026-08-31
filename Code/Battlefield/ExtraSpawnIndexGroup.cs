using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Code.Battlefield
{
    public class ExtraSpawnIndexGroup : MonoBehaviour
    {
        [field: SerializeField] public int NeedCnt { get; private set; }
        public List<EnemySpawnPoint> Points { get; private set; }

        public List<EnemySpawnPoint> GetSpawnPoints()
        {
            Points = GetComponentsInChildren<EnemySpawnPoint>().ToList();
            return Points;
        }
    }
}
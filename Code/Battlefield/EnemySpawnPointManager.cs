using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEngine;

namespace Code.Battlefield
{
    public class EnemySpawnPointManager : MonoBehaviour
    {
        [SerializeField] private EnemySpawnPointSetter[] enemySpawnPointSetters;

        private void Awake()
        {
            foreach (var enemySpawnPointSetter in enemySpawnPointSetters)
            {
                enemySpawnPointSetter.Initialize();
            }
        }
        
        [ContextMenu("UpdateAllEnemySpawnPointSetter")]
        private void UpdateAllEnemySpawnPointSetter()
        {
            enemySpawnPointSetters = FindObjectsByType<EnemySpawnPointSetter>(FindObjectsSortMode.None);
            
            foreach (var enemySpawnPointSetter in enemySpawnPointSetters)
            {
                enemySpawnPointSetter.Initialize();
            }
            
            var battleFieldManager = FindAnyObjectByType<BattlefieldManager>();
            if (battleFieldManager == null) return;

            List<BattlefieldDataSO> list =  enemySpawnPointSetters.Select(s => s.BattlefieldData).ToList();
            battleFieldManager.SetBattleFieldList(list);
            
#if UNITY_EDITOR
            EditorUtility.SetDirty(battleFieldManager);
#endif
        }
    }
}
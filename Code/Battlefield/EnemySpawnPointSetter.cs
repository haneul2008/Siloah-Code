using System.Collections.Generic;
using System.Linq;
using Code.Enemies.Core;
using Code.Enemies.Core.Spawner;
using UnityEditor;
using UnityEngine;

namespace Code.Battlefield
{
    public class EnemySpawnPointSetter : MonoBehaviour
    {
        [SerializeField] private BattlefieldDataSO battlefieldData;
        [SerializeField] private List<EnemySpawnPoint> spawnPointList;
        [SerializeField] private List<ExtraSpawnIndexGroup> extraSpawnPointList;
        [SerializeField] private float extraSpawnDuration = 0.8f;

        public BattlefieldDataSO BattlefieldData => battlefieldData;
        
        public void Initialize()
        {
            spawnPointList = GetComponentsInChildren<EnemySpawnPoint>(true).Where(e => e.SpawnType is EnemySpawnType.GenerateWithOffset or EnemySpawnType.Generate).ToList();
            extraSpawnPointList = GetComponentsInChildren<ExtraSpawnIndexGroup>(true).ToList();
            
            battlefieldData.spawnDataList.Clear();
            for (int i = 0; i < spawnPointList.Count; i++)
            {
                EnemySpawnPoint point = spawnPointList[i];
                EnemySpawnData spawnData = CreateSpawnData(point.TargetEnemyData, point.SpawnPointTrm.position, point.SpawnType);
                battlefieldData.spawnDataList.Add(spawnData);
            }

            battlefieldData.spawnDuration = extraSpawnPointList.Count > 0 ? extraSpawnDuration : 0f;
            
            battlefieldData.extraSpawnDataList.Clear();
            
            for (int i = 0; i < extraSpawnPointList.Count; i++)
            {
                ExtraSpawnIndexGroup pointGroup = extraSpawnPointList[i];

                List<EnemySpawnData> spawnDataList = new List<EnemySpawnData>();
                foreach (var point in pointGroup.GetSpawnPoints())
                {
                    EnemySpawnData spawnData = CreateSpawnData(point.TargetEnemyData, point.SpawnPointTrm.position, point.SpawnType);
                    spawnDataList.Add(spawnData);
                }

                EnemyExtraSpawnData extraSpawnData = new EnemyExtraSpawnData()
                {
                    needCnt = pointGroup.NeedCnt,
                    spawnDataList = spawnDataList
                };
                
                battlefieldData.extraSpawnDataList.Add(extraSpawnData);
            }
            
#if UNITY_EDITOR
            EditorUtility.SetDirty(battlefieldData);
            AssetDatabase.SaveAssets();
#endif
        }

        private EnemySpawnData CreateSpawnData(EnemyDataSO data, Vector3 pos, EnemySpawnType type)
        {
            EnemySpawnData spawnData = new EnemySpawnData
            {
                enemyData = data,
                spawnPos = pos,
                spawnType = type
            };
            
            return spawnData;
        }
    }
}
using Code.Enemies.Core.Attack.AttackerData;
using Code.Enemies.Core.Spawner;
using System;
using System.Collections.Generic;
using UnityEngine;

namespace Assets.Code.Enemies.Core.Attack.AttackerData
{
    [Serializable]
    public struct MultipleEnemySpawnData
    {
        public List<EnemySpawnData> enemies;
        public bool isFixed; //시전자 기준 로컬 포지션인지, 고정 위치인지
    }

    [CreateAssetMenu(fileName = "Enemy spawn attacker data", menuName = "SO/Enemy/Attacker/EnemySpawnAttackerData", order = 0)]
    public class EnemySpawnAttackerDataSO : AbstractAttackerDataSO
    {
        public List<MultipleEnemySpawnData> spawnDatas;
    }
}
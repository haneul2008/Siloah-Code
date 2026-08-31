using System;
using Code.Enemies.Core;
using UnityEngine;

namespace Code.Enemies.Structs
{
    [Serializable]
    public struct TeleportPointData
    {
        public Enemy enemy;
        public Vector3 point;
        
        public TeleportPointData(Vector3 point, Enemy enemy)
        {
            this.point = point;
            this.enemy = enemy;
        }
    }
}
using System;
using System.Linq;
using Code.Combat;
using EventSystem;
using DependencyInjection.Runtime;
using UnityEngine;

namespace Code.Battlefield
{
    public class BattlefieldTeleportPointSetter : MonoBehaviour
    {
        [SerializeField] private Transform[] teleportPoints;
        
        [Inject] private BattleManager _battleManager;
        public void SetTeleportPoint()
        {
            _battleManager.SetTeleportPoint(teleportPoints);
        }

        [ContextMenu("UpdateTeleportPoints")]
        private void UpdateTeleportPoints()
        {
            teleportPoints = GetComponentsInChildren<Transform>()
                .Where(trm => trm != transform).ToArray();
        }
    }
}
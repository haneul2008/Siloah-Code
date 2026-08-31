using Code.Extensions;
using Code.Battlefield;
using EventSystem;
using GondrLib.Dependencies;
using UnityEngine;
using UnityEngine.Events;

namespace Code.Combat
{
    public class CombatTrigger : MonoBehaviour
    {
        public UnityEvent OnTriggerEnterEvent;
        
        [SerializeField] private GameEventChannelSO combatChannel;
        [SerializeField] private LayerMask targetLayer;
        
        [SerializeField] private BattlefieldDataSO battlefieldData;

        [Inject] protected BattlefieldManager _battlefieldManager;

        private bool _isTriggered;
        
        private void OnTriggerEnter(Collider other)
        {
            if (_isTriggered) return;
            if (other.gameObject.IsSameLayer(targetLayer))
            {
                StartCombat();
            }
        }

        protected virtual void StartCombat()
        {
            OnTriggerEnterEvent?.Invoke();
            combatChannel.RaiseEvent(CombatEvents.CombatStartEvent);
            // gameObject.SetActive(false);
            // Destroy(gameObject);
            _isTriggered = true;
            
            _battlefieldManager.StartCombat(battlefieldData, transform.parent.position);
        }

#if UNITY_EDITOR
        private void OnDrawGizmos()
        {
            if (battlefieldData == null) return;

            Gizmos.color = Color.red;
            
            foreach (var spawnData in battlefieldData.spawnDataList)
            {
                Gizmos.DrawCube(spawnData.spawnPos, Vector3.one);
            }
            
            Gizmos.color = Color.yellow;
            
            foreach (var extraSpawnData in battlefieldData.extraSpawnDataList)
            {
                foreach (var spawnData in extraSpawnData.spawnDataList)
                {
                    Gizmos.DrawSphere(spawnData.spawnPos, 0.5f);
                }
            }
            
            Gizmos.color = Color.white;
        }
#endif
    }
}
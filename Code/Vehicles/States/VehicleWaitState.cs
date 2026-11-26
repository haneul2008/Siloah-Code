using System;
using System.Collections;
using Code.Entities;
using Code.Utility.Properties;
using UnityEngine;
using Random = UnityEngine.Random;

namespace Code.Vehicles.States
{
    [Serializable]
    public class VehicleWaitState : VehicleState
    {
        private int _InteractLayer;
        private int _VehicleLayer;
        
        private Coroutine _waitForPatrolTimeCoroutine;

        public override void InitState(Entity entity, PropertyDataSO animParam)
        {
            base.InitState(entity, animParam);
            
            _InteractLayer = LayerMask.NameToLayer("Interactable");
            _VehicleLayer = LayerMask.NameToLayer("Vehicle");
        }

        public override void Enter()
        {
            base.Enter();
            _owner.gameObject.layer = _InteractLayer;

            _waitForPatrolTimeCoroutine = 
                _owner.StartCoroutine(WaitForPatrolTimeCoroutine(Random.Range(1.5f, 3.2f)));
        }

        IEnumerator WaitForPatrolTimeCoroutine(float waitTime)
        {
            yield return new WaitForSeconds(waitTime);
            _owner.ChangeState("PATROL");
        }

        public override void Exit()
        {
            if (_waitForPatrolTimeCoroutine != null)
            {
                _owner.StopCoroutine(_waitForPatrolTimeCoroutine);
                _waitForPatrolTimeCoroutine = null;
            }

            _owner.gameObject.layer = _VehicleLayer;
            
            base.Exit();
        }
    }
}
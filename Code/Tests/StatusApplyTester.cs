using System;
using Code.Modules;
using Code.Statuses;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Code.Tests
{
    public class StatusApplyTester : MonoBehaviour
    {
        [SerializeField] private StatusPayLoad testPayLoad;
        [SerializeField] private ModuleOwner target;
        
        [ContextMenu("Apply")]
        private void Apply()
        {
            if(target is IStatusHandler statusHandler)
            {
                statusHandler.ApplyStatus(testPayLoad);
                Debug.Log("상태를 적용했습니다.");
            }
            else
            {
                Debug.Log("상태이상을 적용할 수 없는 객체입니다.");
            }
        }

        private void Update()
        {
            if(Keyboard.current.tKey.wasPressedThisFrame)
                Apply();
        }
    }
}
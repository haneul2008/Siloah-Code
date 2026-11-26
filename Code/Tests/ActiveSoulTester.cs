using System;
using Code.Skills;
using Code.Souls.Core;
using EventSystem;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Code.Tests
{
    public class ActiveSoulTester : MonoBehaviour
    {
        [SerializeField] private SoulDataListSO soulDataListData;
        [SerializeField] private GameEventChannelSO skillChannel;

#if UNITY_EDITOR
        private void Update()
        {
            if(Keyboard.current.equalsKey.wasPressedThisFrame)
                TestActiveSkills();
        }
#endif

        [ContextMenu("Active Skill")]
        private void TestActiveSkills()
        {
            foreach (var data in soulDataListData.values)
            {
                var evt = SkillEvents.SoulActiveEvent.Initializer(data, true);
                skillChannel.RaiseEvent(evt);
            }
        }
    }
}
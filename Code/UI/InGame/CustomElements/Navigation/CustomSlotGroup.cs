using System;
using System.Linq;
using UnityEngine;

namespace Code.UI.InGame.CustomElements.Navigation
{
    public class CustomSlotGroup : MonoBehaviour
    {
        [Serializable]
        public class SlotStep
        {
            public CustomSlotList[] Slots;
        }

        [SerializeField] private SlotStep[] slotSteps;

        private void Awake()
        {
            for (int i = 0; i < slotSteps.Length; i++)
            {
                var slotStep = slotSteps[i];
                if (slotStep.Slots.Length == 0) continue;

                for (int j = 1; j < slotStep.Slots.Length; j++)
                {
                    var prev = slotStep.Slots[j - 1];
                    var slot = slotStep.Slots[j];
                    prev.AddNeighbour(NavigateDirection.Right, slot);
                    slot.AddNeighbour(NavigateDirection.Left, prev);
                }

                if (i < 1) continue;
                var prevSlotStep = slotSteps[i - 1];
                if (prevSlotStep.Slots.Length == 0) continue;

                foreach (var slot in prevSlotStep.Slots)
                    slot.AddNeighbour(NavigateDirection.Down, slotStep.Slots[0]);

                foreach (var slot in slotStep.Slots)
                    slot.AddNeighbour(NavigateDirection.Up, prevSlotStep.Slots[0]);
            }

            foreach (var step in slotSteps)
            {
                foreach (var slot in step.Slots)
                {
                    slot.OnUpdate += HandleSlotUpdate;
                }
            }
        }

        private void OnDestroy()
        {
            foreach (var step in slotSteps)
            {
                foreach (var slot in step.Slots)
                {
                    slot.OnUpdate -= HandleSlotUpdate;
                }
            }
        }

        private void HandleSlotUpdate()
        {
            foreach (var step in slotSteps)
            {
                foreach (var slot in step.Slots)
                {
                    slot.UpdateNavigationWithoutNotification();
                }
            }
        }
    }
}
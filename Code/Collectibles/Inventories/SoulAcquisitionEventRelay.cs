using System;
using System.Collections.Generic;
using Code.Souls.Core;
using UnityEngine;
using UnityEngine.Events;

namespace Code.Collectibles.Inventories
{
    public class SoulAcquisitionEventRelay : MonoBehaviour
    {
        [Serializable]
        public class ElementEvent
        {
            public ElementType elementType;
            public UnityEvent OnAcquired = new();
        }

        [SerializeField] private List<ElementEvent> elementEvents = new();

        public void HandleSoulAcquired(SoulDataSO soulData)
        {
            if (soulData == null) return;

            foreach (ElementEvent entry in elementEvents)
            {
                if (entry != null && entry.elementType == soulData.elementType)
                    entry.OnAcquired?.Invoke();
            }
        }
    }
}

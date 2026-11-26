using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Code.UI.InGame.CustomElements.Navigation
{
    public abstract class CustomSlotList : MonoBehaviour
    {
        [SerializeField] protected bool inversedChildren = false;
        public bool InversedChildren => inversedChildren;
        protected List<CustomNaviSlot> slots = new List<CustomNaviSlot>();
        public IReadOnlyList<CustomNaviSlot> Slots => slots;
        public virtual CustomNaviSlot DefaultSlot => slots.FirstOrDefault(x => x.IsActive);
        
        public bool IsActive
        {
            get
            {
                if (slots == null || slots.Count == 0) return false;
                var result = slots.Any(slot => slot.IsActive);
                // if(result) Debug.Log($"{slots.FirstOrDefault(slot=>slot.IsActive)} is active in {name}");
                return slots.Any(slot => slot.IsActive);
            }
        }

        protected Dictionary<NavigateDirection, CustomSlotList> neighbors =
            new Dictionary<NavigateDirection, CustomSlotList>();

        private bool _needUpdate;
        private bool _isInitialized = false;
        private bool _areSlotsCollected;

        protected virtual bool IncludeInactiveSlots => false;
        
        public Action OnUpdate;

        private void Awake()
        {
            CollectSlots();
        }

        private void CollectSlots()
        {
            if (_areSlotsCollected) return;

            slots = GetComponentsInChildren<CustomNaviSlot>(IncludeInactiveSlots).ToList();
            foreach (var slot in slots)
            {
                slot.OnActivated += HandleActivatedChange;
            }

            _areSlotsCollected = true;
        }

        private void Start()
        {
            if(!_isInitialized) Initialize();
            _needUpdate = true;
        }

        protected virtual void Initialize()
        {
            // MVPComposer can initialize this list before its Awake runs.
            CollectSlots();
            _isInitialized = true;
        }

        private void OnDestroy()
        {
            foreach (var slot in slots)
            {
                slot.OnActivated -= HandleActivatedChange;
            }
        }

        private void LateUpdate()
        {
            if(!_isInitialized) Initialize();
            if (!_needUpdate) return;
            UpdateNavigation();
            OnUpdate?.Invoke();
            _needUpdate = false;
        }

        private void HandleActivatedChange(bool obj)
        {
            _needUpdate = true;
        }

        public void AddedChild(GameObject added)
        {
            if (added.TryGetComponent(out CustomNaviSlot slot))
                AddedChild(slot);
        }

        public void AddedChild(CustomNaviSlot slot)
        {
            slots.Add(slot);
            slot.OnActivated += HandleActivatedChange;
            _needUpdate = true;
        }

        public void RemovedChild(GameObject removed)
        {
            if (removed.TryGetComponent(out CustomNaviSlot slot))
                RemovedChild(slot);
        }

        public void RemovedChild(CustomNaviSlot slot)
        {
            slots.Remove(slot);
            slot.OnActivated -= HandleActivatedChange;
            _needUpdate = true;
        }

        public void AddNeighbour(NavigateDirection dir, CustomSlotList neighbour)
        {
            neighbors.Add(dir, neighbour);
            _needUpdate = true;
        }

        public void UpdateNavigationWithoutNotification()
        {
            if(!_isInitialized) Initialize();
            UpdateNavigation();
            _needUpdate = false;
        }

        protected abstract void UpdateNavigation();
        public abstract CustomNaviSlot GetVerticalSlot(int i, NavigateDirection toDir);
        public abstract CustomNaviSlot GetHorizontalSlot(int i, NavigateDirection toDir);
    }
}

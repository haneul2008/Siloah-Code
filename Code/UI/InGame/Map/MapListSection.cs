using System;
using System.Collections.Generic;
using System.Linq;
using Code.Stages;
using Code.UI.InGame.Models;
using Code.UI.Interface;
using UnityEngine;
using UnityEngine.UI;

namespace Code.UI.InGame.Map
{
    public class MapListSection : UISection, IUIBindable
    {
        [SerializeField] private MapPawn mapPawn;

        private Dictionary<StageDataSO, MapStamp> _infoDict = new();
        private MapStamp[] _mapStamps;
        public Enum BindKey => MapUIProperty.ActiveStages;

        private MapStamp _lastStamp;
        private MapStamp _defaultStamp;
        public override Selectable FirstSelectable
        {
            get
            {
                if (_infoDict == null || _infoDict.Count == 0 || _mapStamps == null) return null;
                if (_lastStamp != null) return _lastStamp.PointerHandler;
                if (_defaultStamp != null) return _defaultStamp.PointerHandler;
                return _mapStamps[0].PointerHandler;
            }
        }

        public Action<StageDataSO> OnFocus;
        public Action<StageDataSO> OnPress;

        public void Bind(object v)
        {
            if (v is not List<StageDataSO> dataList)
            {
                foreach (var info in _mapStamps)
                    info.SetInteractable(false);
                return;
            }

            for (int i = 0; i < _mapStamps.Length; i++)
            {
                var stamp = _mapStamps[i];
                var active = dataList.Contains(stamp.TargetData);
                // Debug.Log($"Is {stamp.TargetData} active? : {active}");
                stamp.SetInteractable(active);
            }
        }

        public void Initialize()
        {
            _mapStamps = GetComponentsInChildren<MapStamp>();
            // _infoDict = _mapStamps.ToDictionary(x => x.TargetData);

            foreach (var stamp in _mapStamps)
            {
                stamp.OnFocus += HandleFocus;

                if (stamp.TargetData == null) continue;

                stamp.OnPress += HandlePress;
                _infoDict.Add(stamp.TargetData, stamp);
            }
        }

        private void OnDestroy()
        {
            foreach (var stamp in _mapStamps)
            {
                stamp.OnFocus -= HandleFocus;
                stamp.OnPress -= HandlePress;
            }
        }

        private void HandleFocus(MapStamp obj)
        {
            if (obj == null) return;
            _lastStamp = obj;
            mapPawn.MoveTo(obj.transform.position);
            OnFocus?.Invoke(obj.TargetData);
        }

        private void HandlePress(StageDataSO obj) => OnPress?.Invoke(obj);

        public void SetDefaultStamp(StageDataSO stage)
        {
            if (!_infoDict.TryGetValue(stage, out var info)) return;
            if(!info.PointerHandler.interactable) return;
            _defaultStamp = info;
            info.PointerHandler.Select();
        }
    }
}
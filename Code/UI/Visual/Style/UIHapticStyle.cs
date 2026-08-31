using System;
using System.Collections.Generic;
using System.Linq;
using Cysharp.Threading.Tasks;
using Lofelt.NiceVibrations;
using MoreMountains.Feedbacks;
using UnityEngine;

namespace Code.UI.Visual.Style
{
    public class UIHapticStyle : MonoBehaviour, IStyle
    {
        [SerializeField] private List<FeelStyleData> styleDatas = new List<FeelStyleData>();
        [SerializeField, Range(0f, 1f)] private float focusStrength = 0.3f;

        private Dictionary<string, HapticPatterns.PresetType> _states = new Dictionary<string, HapticPatterns.PresetType>();
        private List<string> _currentStates = new List<string>();
        
        private bool _initialized = false;
        
        public void Initialize(GameObject tar)
        {
            _states = styleDatas.ToDictionary(x => x.State, x => x.PresetType);
        }
        private async void Start()
        {
            await UniTask.NextFrame();
            await UniTask.NextFrame();
            _initialized = true;
        }
        public UniTask AddState(string state, int priority = 0)
        {
            if (!_initialized)
                return UniTask.CompletedTask;
            if (_states.TryGetValue(state, out var preset))
            {
                float strength = state == "focus" ? focusStrength : 1f;
                HapticPatterns.PlayPreset(preset, strength);
                if (!_currentStates.Contains(state))
                    _currentStates.Add(state);
            }

            return UniTask.CompletedTask;
        }

        public UniTask RemoveState(string state)
        {
            if (!_currentStates.Contains(state) || !_initialized) return UniTask.CompletedTask;
            _currentStates.Remove(state);

            return UniTask.CompletedTask;
        }

        public UniTask ClearStates()
        {
            return UniTask.CompletedTask;
        }
    }

    [Serializable]
    public class FeelStyleData
    {
        public string State = "default";
        public HapticPatterns.PresetType PresetType;
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using Cysharp.Threading.Tasks;
using Lofelt.NiceVibrations;
using UnityEngine;

namespace Code.UI.Visual.Effect
{
    public class UIHapticEffect : MonoBehaviour, IEffect
    {
        [SerializeField] private List<FeelStyleData> effectDatas = new List<FeelStyleData>();
        [SerializeField, Range(0f, 1f)] private float focusStrength = 0.3f;

        private Dictionary<string, HapticPatterns.PresetType> _effects =
            new Dictionary<string, HapticPatterns.PresetType>();

        private bool _initialized = false;

        public void Initialize(GameObject tar)
        {
            _effects = effectDatas.ToDictionary(x => x.State, x => x.PresetType);
        }

        public UniTask PlayEffect(string effect, int priority = 0)
        {
            if (!_initialized)
                return UniTask.CompletedTask;
            if (_effects.TryGetValue(effect, out var preset))
            {
                HapticPatterns.PlayPreset(preset, focusStrength);
            }

            return UniTask.CompletedTask;
        }

        private async void Start()
        {
            await UniTask.NextFrame();
            await UniTask.NextFrame();
            _initialized = true;
        }
    }

    [Serializable]
    public class FeelStyleData
    {
        public string State = "default";
        public HapticPatterns.PresetType PresetType;
    }
}
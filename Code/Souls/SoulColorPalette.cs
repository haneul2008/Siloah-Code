using System;
using System.Collections.Generic;
using System.Linq;
using Code.Souls.Core;
using JetBrains.Annotations;
using UnityEngine;

namespace Code.Souls
{
    [Serializable]
    public struct SoulColorPair
    {
        [ColorUsage(true, true)] public Color color;
        public SoulType type;
    }
    
    [CreateAssetMenu(fileName = "SoulColorPalette", menuName = "SO/Soul/Palette", order = 0)]
    public class SoulColorPalette : ScriptableObject
    {
        [Header("Color")]
        [SerializeField] private List<SoulColorPair> soulColors;

        private Dictionary<SoulType, Color> _soulTypeColorDict;

        public void Initialize()
        {
            _soulTypeColorDict = soulColors.ToDictionary(p => p.type, p => p.color);
        }
        
        public Color GetSoulColor(SoulType soulType)
        {
            if(_soulTypeColorDict == null) Initialize();
            
            return _soulTypeColorDict != null && _soulTypeColorDict.TryGetValue(soulType, out Color color) ? color : Color.white;
        }
    }
}
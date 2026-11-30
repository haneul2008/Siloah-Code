using DependencyInjection.Runtime;
using System;
using UnityEngine;

namespace Code.Combat
{
    public enum ComboResetType
    {
        Time,
        Consume
    }
    
    [Provide(typeof(ComboManager))]
    public class ComboManager : MonoBehaviour
    {
        public event Action<int> OnComboCountChanged;
        public event Action<ComboResetType> OnComboCountResetEvent;

        [SerializeField] private float comboResetTime = 2f;
        private int _comboCount;
        private float _lastComboTime;
        
        /// <summary>
        /// 플레이어 공격 지속 수
        /// </summary>
        public int ComboCount
        {
            get => _comboCount;
            set
            {
                _comboCount = Mathf.Max(0, value);
                OnComboCountChanged?.Invoke(_comboCount);
            }
        }

        public bool IsPauseTimer { get; set; } = false;

        private void Update()
        {
            if (IsPauseTimer) return;

            if (ComboCount != 0 && Time.time > _lastComboTime + comboResetTime)
            {
                ResetComboCount(ComboResetType.Time);
            }
        }

        public void AddCombo(int amount = 1)
        {
            ComboCount += amount;
            _lastComboTime = Time.time;
        }

        public void ResetComboCount(ComboResetType resetType)
        {
            ComboCount = 0;
            OnComboCountResetEvent?.Invoke(resetType);
        }
    }
}
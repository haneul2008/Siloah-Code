using System;
using Code.Players.AttackSystem.Data;

namespace Code.Players.AttackSystem.Runtime
{
    public sealed class AttackComboProgress
    {
        public event Action<int> OnCurrentIndexChanged;
        
        public AttackComboDataSO Combo { get; private set; }
        public AttackComboGroupSO Group { get; private set; }

        private int _currentIndex;
        public int CurrentIndex
        {
            get => _currentIndex;
            private set
            {
                _currentIndex = value;
                OnCurrentIndexChanged?.Invoke(_currentIndex);
            }
        }
        public int NextIndex { get; private set; }
        public bool LastAttackSuccess { get; private set; }
        public bool HasAttackTriggered { get; private set; }
        public bool IsAttackInProgress { get; private set; }

        private bool _chainOpen;
        private float _lastAttackEndTime;

        ///콤보를 사용할 수 있는 상태이고 공격중이거나 콤보 리셋 시간이 지나지 않음
        public bool IsChainActive(float now, float resetTime) =>
            _chainOpen && (IsAttackInProgress || now <= _lastAttackEndTime + resetTime);
        
        public AttackComboDataSO SelectCombo(AttackComboGroupSO group, float now, float resetTime)
        {
            if (group == null) return null;
            
            bool continueHit = IsChainActive(now, resetTime) && Group == group &&
                               group.Contains(Combo) && LastAttackSuccess;
            
            return continueHit ? group.hitCombo : group.firstCombo;
        }

        ///다음 콤보 값 가져오기
        public int GetNextComboIndex(AttackComboDataSO combo, AttackComboGroupSO group, float now, float resetTime) =>
            IsChainActive(now, resetTime) && Combo == combo && Group == group ? NextIndex : 0;
        
        /// 공격 시작 전 값 초기화 및 설정
        public void Start(AttackComboDataSO combo, AttackComboGroupSO group, float now, float resetTime)
        {
            CurrentIndex = GetNextComboIndex(combo, group, now, resetTime);
            Combo = combo;
            Group = group;
            NextIndex = CurrentIndex;
            LastAttackSuccess = false;
            HasAttackTriggered = false;
            IsAttackInProgress = true;
            _chainOpen = true;
        }
        
        ///막타이거나 콤보를 이어갈 수 없는 공격인가
        public bool IsFinisher => Combo != null 
                                  && CurrentIndex < Combo.MaxComboCount 
                                  && Combo[CurrentIndex] != null 
                                  && (!Combo[CurrentIndex].canContinueAttack 
                                      || ((Group == null || Combo == Group.hitCombo) 
                                          && CurrentIndex == Combo.MaxComboCount - 1));
        
        public void RecordHit(bool success)
        {
            if (!IsAttackInProgress || Combo == null || Combo.MaxComboCount == 0)
                return;

            HasAttackTriggered = true;
            
            // 같은 공격에서 한 번이라도 적중했다면 이후 판정이 빗나가도 적중 기록을 유지한다.
            LastAttackSuccess |= success;
            NextIndex = (CurrentIndex + 1) % Combo.MaxComboCount;
            _chainOpen = Combo[CurrentIndex].canContinueAttack && !IsFinisher;
        }

        public void FinishAttack(float now)
        {
            IsAttackInProgress = false;
            _lastAttackEndTime = now;
            if (!HasAttackTriggered) _chainOpen = false;
        }

        public void Clear()
        {
            Group = null;
            CurrentIndex = 0;
            NextIndex = 0;
            LastAttackSuccess = false;
            HasAttackTriggered = false;
            IsAttackInProgress = false;
            _chainOpen = false;
        }
    }
}

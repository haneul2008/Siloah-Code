using Code.Players.AttackSystem.Data;

namespace Code.Players.AttackSystem.Selection
{
    /// <summary>공격 그룹 선택 시점의 상태. 공유 SO에는 공격자별 런타임 상태를 저장하지 않는다.</summary>
    public readonly struct AttackComboContext
    {
        public bool IsGrounded { get; }
        public float Height { get; }
        public bool IsChainActive { get; }
        public AttackComboGroupSO CurrentGroup { get; }
        public AttackComboDataSO CurrentCombo { get; }

        public AttackComboContext(bool isGrounded, float height, bool isChainActive,
            AttackComboGroupSO currentGroup, AttackComboDataSO currentCombo)
        {
            IsGrounded = isGrounded;
            Height = height;
            IsChainActive = isChainActive;
            CurrentGroup = currentGroup;
            CurrentCombo = currentCombo;
        }
    }
}

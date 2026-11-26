using UnityEngine;
using UnityEngine.Serialization;

namespace Code.Players.AttackSystem.Data
{
    [CreateAssetMenu(fileName = "AttackComboData", menuName = "SO/Combat/AttackComboData", order = 0)]
    public class AttackComboDataSO : ScriptableObject
    {
        [FormerlySerializedAs("comboType")]
        [Min(0)] public int animatorComboId;

        [Header("Movement on attack exit")]
        public bool stopMovementOnExit;
        public bool notifyLandingOnGroundedExit;
        
        public AttackActionDataSO[] actions;
        public AttackActionDataSO this[int index] => actions[index];
        
        public int MaxComboCount => actions?.Length ?? 0;
    }
}

using UnityEngine;

namespace Code.Players.AttackSystem.Data
{
    [CreateAssetMenu(fileName = "AttackComboGroup", menuName = "SO/Combat/AttackComboGroup")]
    public class AttackComboGroupSO : ScriptableObject
    {
        public AttackComboDataSO firstCombo;
        public AttackComboDataSO hitCombo;

        public bool Contains(AttackComboDataSO combo) =>
            combo != null && (combo == firstCombo || combo == hitCombo);
    }
}

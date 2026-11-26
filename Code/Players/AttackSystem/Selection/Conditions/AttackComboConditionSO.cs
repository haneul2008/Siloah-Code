using UnityEngine;

namespace Code.Players.AttackSystem.Selection.Conditions
{
    public abstract class AttackComboConditionSO : ScriptableObject
    {
        public abstract bool Matches(in AttackComboContext context);
    }
}

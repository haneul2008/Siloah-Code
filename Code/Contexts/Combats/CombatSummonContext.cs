using Code.Combat;
using Code.Combat.Attacks;
using Code.Contexts.Summons;
using Code.Modules;
using UnityEngine;

namespace Code.Contexts.Combats
{
    public class CombatSummonContext<T> : SummonContext where T : BaseCombatDataSO
    {
        public T Data { get; private set; }
        public IAttackSource AttackSource { get; private set; }
        public DamageContext DamageContext { get; private set; }
        public bool CanStackCombo { get; private set; }
        
        public CombatSummonContext(ModuleOwner owner, Vector3 position, Vector3 rotation, T data, IAttackSource source, DamageContext damageContext, bool canStackCombo) : base(owner, position, rotation)
        {
            Data = data;
            AttackSource = source;
            DamageContext = damageContext;
            CanStackCombo = canStackCombo;
        }
    }
}
using System;
using System.Collections.Generic;
using System.Linq;
using Code.Combat.Attacks;
using Code.Contexts.Combats;
using Code.Detectors.Datas;
using Code.Entities.FSM;
using Code.Skills.Core;
using Code.Skills.Passives.ContextModifiers;
using Code.Statuses;
using UnityEngine;

namespace Code.Skills.ActiveSkills.UltimateSkills.ComboSlashSkills
{
    [Serializable]
    public class ComboSlashStep
    {
        public int comboCount; //해당 콤보 이하 일 때
        public GameObject prefab;
        public DetectorDataSO damageCasterData;
        public AttackDataSO attackData;
        public float duration;
        public StateDataSO stateData;
        public List<StatusPayLoad> statusPayLoads;
        [SerializeReference, SubclassSelector] public List<ISkillAction> costs;
        [SerializeReference, SubclassSelector] public List<ISkillCondition> requires;
        [SerializeReference, SubclassSelector] public List<IContextModify<DamageContext>> modifiers;
    }

    [CreateAssetMenu(fileName = "Combo slash skill data", menuName = "SO/Skill/Ultimate/ComboSlashSkill", order = 0)]
    public class ComboSlashSkillDataSO : ActiveSkillDataSO, IStateChangeable
    {
        [field: SerializeField] public StateChangeCondition Condition { get; private set; }
        [field: SerializeField] public StateDataSO StateData { get; set; }
        [field: SerializeField] public bool IsPreInput { get; private set; }

        public List<ComboSlashStep> comboSteps;

        private void OnValidate()
        {
            comboSteps = comboSteps?.OrderBy(step => step.comboCount).ToList();
        }
    }
}
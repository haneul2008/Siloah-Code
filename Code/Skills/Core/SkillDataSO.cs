using Code.Core;
using Code.Entities.StatSystem;
using Code.Souls.Core;
using UnityEngine;

namespace Code.Skills.Core
{
    public abstract class SkillDataSO : DisplayableSO
    {
        public StatSO majorDamageStat; // 신 스킬 : 신 데미지 스탯, 악마 스킬 : 악마 데미지 스탯
        public string skillName;
        public SoulType soulType;
        public Color signatureColor;
        [SerializeReference, SubclassSelector] public IFactory<ISkillLogic> factory;
    }
}
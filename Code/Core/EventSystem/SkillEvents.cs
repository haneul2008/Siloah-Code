using Code.Entities.StatSystem;
using Code.Parts;
using Code.Skills;
using Code.Skills.Core;
using Code.Souls.Core;

namespace EventSystem
{
    public static class SkillEvents
    {
        public static readonly SoulActiveEvent SoulActiveEvent = new SoulActiveEvent();
        public static readonly PlayerSoulEquipEvent PlayerSoulEquipEvent = new PlayerSoulEquipEvent();
        public static readonly PlayerSoulChangeEvent PlayerSoulChangeEvent = new PlayerSoulChangeEvent();
        public static readonly PlayerRemoveEquipSoulEvent PlayerRemoveEquipSoulEvent = new PlayerRemoveEquipSoulEvent();
        public static readonly PartActiveEvent PartActiveEvent = new PartActiveEvent();
        public static readonly PlayerRemoveEquipPartEvent PlayerRemoveEquipPartEvent = new PlayerRemoveEquipPartEvent();
        public static readonly PlayerEquipPartEvent PlayerEquipPartEvent = new PlayerEquipPartEvent();
    }

    public class SoulActiveEvent : GameEvent
    {
        public SoulDataSO targetSoul;
        public bool isActive;

        public SoulActiveEvent Initializer(SoulDataSO targetSoul, bool isActive)
        {
            this.targetSoul = targetSoul;
            this.isActive = isActive;
            return this;
        }
    }

    public class PlayerSoulEquipEvent : GameEvent
    {
        public SoulType targetType;
        public SoulDataSO targetSoul;

        public PlayerSoulEquipEvent Initializer(SoulType type, SoulDataSO ability)
        {
            targetType = type;
            targetSoul = ability;
            return this;
        }
    }

    public class PlayerSoulChangeEvent : GameEvent
    {
        public SoulDataSO targetSoul;
        public SkillKeyMatchData[] skillKeyMatches;
        public bool isSwitch;

        public PlayerSoulChangeEvent Initializer(SoulDataSO soul, SkillKeyMatchData[] skillKeyMatches = null,
            bool isSwitch = false)
        {
            targetSoul = soul;
            this.skillKeyMatches = skillKeyMatches;
            this.isSwitch = isSwitch;
            return this;
        }
    }

    public class PlayerRemoveEquipSoulEvent : GameEvent
    {
        public SoulType targetType;
        public SoulDataSO targetSoul;

        public PlayerRemoveEquipSoulEvent Initializer(SoulType type, SoulDataSO soul)
        {
            targetType = type;
            targetSoul = soul;
            return this;
        }
    }

    public class PlayerRemoveEquipPartEvent : GameEvent
    {
        public SoulType soulType;
        public PartDataSO partData;
        public PlayerRemoveEquipPartEvent Initializer(PartDataSO data, SoulType type)
        {
            partData = data;
            soulType = type;
            return this;
        }
    }

    public class PlayerEquipPartEvent : GameEvent
    {
        public SoulType soulType;
        public PartDataSO partData;
        public PlayerEquipPartEvent Initializer(PartDataSO data, SoulType type)
        {
            partData = data;
            soulType = type;
            return this;
        }
    }

    public class PartActiveEvent : GameEvent
    {
        public PartDataSO partData;
        public bool isActive;
        public PartActiveEvent Initializer(PartDataSO partData, bool isActive)
        {
            this.partData = partData;
            this.isActive = isActive;
            return this;
        }
    }


    public class SkillLockEvent : GameEvent
    {
        public ActiveSkillDataSO targetSkill;
        public SkillKeyType targetKey;
        public bool isLock;

        public SkillLockEvent Initializer(ActiveSkillDataSO targetSkill, SkillKeyType targetKey, bool isLock)
        {
            this.targetSkill = targetSkill;
            this.targetKey = targetKey;
            this.isLock = isLock;
            return this;
        }
    }
}

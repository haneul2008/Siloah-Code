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
        //파츠
        public static readonly PartActiveEvent PartActiveEvent = new PartActiveEvent();
        public static readonly PlayerRemoveEquipPartEvent PlayerRemoveEquipPartEvent = new PlayerRemoveEquipPartEvent();
        public static readonly PlayerEquipPartEvent PlayerEquipPartEvent = new PlayerEquipPartEvent();
    }
    
    //인벤토리에 소울 추가, 제거 요청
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

    //슬롯에 새로운 소울을 장착 요청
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

    //현재 사용하는 슬롯이 다른 슬롯의 소울로 변경되었음을 알림
    public class PlayerSoulChangeEvent : GameEvent
    {
        public SoulDataSO targetSoul;
        public SkillKeyMatchData[] skillKeyMatches;
        
        public PlayerSoulChangeEvent Initializer(SoulDataSO soul, SkillKeyMatchData[] skillKeyMatches = null)
        {
            targetSoul = soul;
            this.skillKeyMatches = skillKeyMatches;
            return this;
        }
    }

    //해당 슬롯 삭제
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
    
    //현재 스킬의 업그레이드 파츠 장착 요청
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
    
    //현재 스킬의 업그레이드 파츠 장착 해제 요청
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
    
    //현재 스킬의 업그레이드 파츠 장착 요청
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


    //해당 스킬 사용 가능 여부 변경 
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

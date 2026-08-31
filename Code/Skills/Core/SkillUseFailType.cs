using System;

namespace Code.Skills.Core
{
    [Flags]
    public enum SkillUseFailType
    {
        NONE = 0, 
        IN_USE = 1,
        COOLDOWN = 2,
        MANA = 4, 
        HEALTH = 8, 
        COMBO_COUNT = 16,
        GROUND_STATE = 32, 
        AIR_STATE = 64,
        STAND_STATE = 128,
        EVERYTHING = NONE | MANA | HEALTH | COMBO_COUNT | GROUND_STATE | AIR_STATE | STAND_STATE
    }
}
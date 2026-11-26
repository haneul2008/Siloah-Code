using System;
using System.Collections.Generic;
using Code.Battlefield;
using Code.Stages;
using UnityEngine;

namespace Code.Cheats
{
    [Serializable]
    public sealed class CheatBattlefieldEntry
    {
        public BattlefieldDataSO battlefield;
        public string triggerParentName;
    }

    [Serializable]
    public sealed class CheatStageBattlefields
    {
        public StageDataSO stage;
        public List<CheatBattlefieldEntry> battlefields = new();
    }

    public sealed class CheatBattlefieldCatalogSO : ScriptableObject
    {
        public List<CheatStageBattlefields> stages = new();
    }
}

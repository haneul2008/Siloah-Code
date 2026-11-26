using EventSystem;
using Code.Entities.StatSystem;
using Code.Stages;
using UnityEngine;

namespace Code.Cheats
{
    public sealed class CheatReferencesSO : ScriptableObject
    {
        [field: SerializeField] public GameEventChannelSO SkillChannel { get; private set; }
        [field: SerializeField] public StatOverrideListSO PlayerStatList { get; private set; }
        [field: SerializeField] public StageActiveManagerSO StageManager { get; private set; }
    }
}

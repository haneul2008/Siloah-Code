using Code.Collectibles.Core;
using Code.Entities.StatSystem;
using UnityEngine;

namespace Code.Parts
{
    [CreateAssetMenu(fileName = "Skill part data", menuName = "SO/SkillPart/SkillPart", order = 0)]
    public class PartDataSO : CollectibleDataSO
    {
        [Header("Visual")]
        public Sprite partVisual;
        
        [Header("Data")]
        public StatUpgradeDataSO statUpgradeData;
        
        [Header("Probability")]
        [Range(0, 100)] public int weight;
    }
}
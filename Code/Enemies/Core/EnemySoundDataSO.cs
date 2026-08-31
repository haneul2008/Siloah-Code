using System.Collections.Generic;
using Ami.BroAudio;
using UnityEngine;

namespace Code.Enemies.Core
{
    [CreateAssetMenu(fileName = "EnemySoundDataSO", menuName = "SO/Enemy/Sound/EnemySoundDataSO", order = 0)]
    public class EnemySoundDataSO : ScriptableObject
    {
        [Header("Dead Sound")]
        [Range(0f, 100f)] public int deadWeight = 100;
        public List<SoundID> deadSounds;
        
        [Header("Hit Sound")]
        [Range(0f, 100f)] public int hitWeight = 100;
        public List<SoundID> hitSounds;
        
        [Header("Idle Sound")]
        [Range(0f, 100f)] public int idleWeight = 100;
        public List<SoundID> idleSounds;
    }
}
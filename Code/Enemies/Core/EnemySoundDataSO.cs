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
        [Tooltip("Skip the death sound only for this enemy's KillEnemy cleanup damage (e.g. egg hatching).")]
        public bool suppressSelfKillDeathSound;
        
        [Header("Hit Sound")]
        [Range(0f, 100f)] public int hitWeight = 100;
        public List<SoundID> hitSounds;
        
        [Header("Idle Sound")]
        [Range(0f, 100f)] public int idleWeight = 100;
        public List<SoundID> idleSounds;

        [Header("Action Sounds")]
        public SoundID beforeLandingSound;
        public SoundID landingSound;
        public SoundID spawnSound;
        public SoundID hatchSound;
    }
}

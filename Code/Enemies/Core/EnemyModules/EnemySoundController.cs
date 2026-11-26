using System.Collections.Generic;
using Ami.BroAudio;
using Code.Entities;
using Code.Modules;
using UnityEngine;

namespace Code.Enemies.Core.EnemyModules
{
    public class EnemySoundController : MonoBehaviour, IModule, IAfterInitModule, IEnemyDataSettable
    {
        private EnemySoundDataSO soundData;
        private Enemy _enemy;

        private bool _playedDeadSound;
        
        public void Initialize(ModuleOwner owner)
        {
            _enemy = owner as Enemy;
            Debug.Assert(_enemy != null, "_enemy != null");

            _playedDeadSound = false;
        }
        
        public void AfterInitialize()
        {
            _enemy.OnDeadEvent.AddListener(PlayDeadSound);
            _enemy.OnHitEvent.AddListener(PlayHitSound);
        }
        
        private void OnDestroy()
        {
            _enemy.OnDeadEvent.RemoveListener(PlayDeadSound);
            _enemy.OnHitEvent.RemoveListener(PlayHitSound);
        }
        
        public void SetEnemyData(EnemyDataSO enemyData)
        {
            soundData = enemyData.soundData;
            _playedDeadSound = false;
        }
        
        private void PlayDeadSound(Entity _)
        {
            if(soundData == null || soundData.deadSounds == null || soundData.deadSounds.Count <= 0 || _playedDeadSound)
                return;

            _playedDeadSound = true;
            if (soundData.suppressSelfKillDeathSound && _enemy.WasKilledBySelf)
                return;
            RandomPlaySound(soundData.deadSounds, soundData.deadWeight);
        }

        private void PlayHitSound(int _)
        {
            if(soundData == null || soundData.hitSounds == null || soundData.hitSounds.Count <= 0)
                return;
            
            RandomPlaySound(soundData.hitSounds, soundData.hitWeight);
        }

        private void RandomPlaySound(List<SoundID> sounds, int weight)
        {
            int randWeight = Random.Range(0, 100);

            if (randWeight <= weight)
            {
                int rand = Random.Range(0, sounds.Count);
                
                SoundID soundID = sounds[rand];

                if (soundID.IsValid())
                {
                    BroAudio.Play(soundID);
                }
            }
        }

        public void PlayBeforeLandingSound() => PlaySound(soundData?.beforeLandingSound ?? SoundID.Invalid);
        public void PlayLandingSound() => PlaySound(soundData?.landingSound ?? SoundID.Invalid);
        public void PlaySpawnSound() => PlaySound(soundData?.spawnSound ?? SoundID.Invalid);
        public void PlayHatchSound() => PlaySound(soundData?.hatchSound ?? SoundID.Invalid);

        private static void PlaySound(SoundID sound)
        {
            if (sound.IsValid())
                BroAudio.Play(sound);
        }
    }
}

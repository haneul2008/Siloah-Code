using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Ami.BroAudio;
using Ami.Extension;
using Code.Modules;
using UnityEngine;

namespace Code.Feedbacks
{
    [Serializable]
    public struct LongSoundData
    {
        public SoundID soundID;
        public string key;
    }

    public class LongSoundControlModule : MonoBehaviour, IModule
    {
        [SerializeField] private List<LongSoundData> soundList;

        private Dictionary<string, SoundID> _soundIDDict;
        private Dictionary<string, IAudioPlayer> _audioPlayerDict;
        private Dictionary<string, int> _playFrameDict;

        public void Initialize(ModuleOwner owner)
        {
            _soundIDDict = soundList.ToDictionary(data => data.key, data => data.soundID);
            _audioPlayerDict = soundList.ToDictionary(data => data.key, _ => default(IAudioPlayer));
            _playFrameDict = new Dictionary<string, int>();
        }

        public void PlaySound(string key)
        {
            if (!_soundIDDict.TryGetValue(key, out SoundID soundID) || !soundID.IsValid())
            {
                return;
            }

            IAudioPlayer player = BroAudio.Play(soundID).SetFadeOutEase(Ease.OutQuint);

            _audioPlayerDict[key] = player;
            _playFrameDict[key] = Time.frameCount;
        }

        public void StopSound(string key)
        {
            if (!_audioPlayerDict.TryGetValue(key, out IAudioPlayer player))
                return;

            bool wasRequestedThisFrame =
                _playFrameDict.TryGetValue(key, out int playFrame) 
                && playFrame == Time.frameCount;

            _audioPlayerDict[key] = null;
            _playFrameDict.Remove(key);

            if (player == null || !player.IsActive)
                return;

            if (wasRequestedThisFrame)
            {
                StartCoroutine(StopNextFrame(player));
            }
            else
            {
                player.Stop(1f);
            }
        }

        private static IEnumerator StopNextFrame(IAudioPlayer player)
        {
            yield return null;

            if (player.IsActive)
                player.Stop(1f);
        }
    }
}
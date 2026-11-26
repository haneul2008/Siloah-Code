using System;
using System.Collections.Generic;
using System.Linq;
using Ami.BroAudio;
using Cysharp.Threading.Tasks;
using UnityEngine;

namespace Code.UI.Visual.Effect
{
    public class UISoundEffect : MonoBehaviour, IEffect
    {

        [SerializeField] private List<SoundStyleData> effectDatas = new List<SoundStyleData>();
        private Dictionary<string, SoundID> _effects;
        private IAudioPlayer _audioPlayer;

        private bool _initialized = false;

        public void Initialize(GameObject tar)
        {
            _effects = effectDatas.ToDictionary(x => x.State, x => x.SoundID);
        }

        private async void Start()
        {
            await UniTask.NextFrame();
            await UniTask.NextFrame();
            _initialized = true;
        }

        public UniTask PlayEffect(string effect, int priority = 0)
        {
            if (!_initialized)
            {
                return UniTask.CompletedTask;
            }
            if (_effects.TryGetValue(effect, out SoundID soundID))
            {
                if (_audioPlayer != null && _audioPlayer.IsPlaying) _audioPlayer.Stop();
                if (soundID.IsValid())
                    _audioPlayer = BroAudio.Play(soundID);
            }

            return UniTask.CompletedTask;
        }
    }
    [Serializable]
    public class SoundStyleData
    {
        public string State = "default";
        public SoundID SoundID;
    }
}
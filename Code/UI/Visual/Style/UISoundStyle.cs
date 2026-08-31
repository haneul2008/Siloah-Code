using System;
using System.Collections.Generic;
using System.Linq;
using Ami.BroAudio;
using Cysharp.Threading.Tasks;
using UnityEngine;

namespace Code.UI.Visual.Style
{
    public class UISoundStyle : MonoBehaviour, IStyle
    {
        [SerializeField] private SoundStyleData defaultState;
        [SerializeField] private List<SoundStyleData> styleDatas = new List<SoundStyleData>();
        private Dictionary<string, SoundID> _states;
        private List<string> _currentStates = new List<string>();
        private IAudioPlayer _audioPlayer;

        private bool _initialized = false;

        public void Initialize(GameObject tar)
        {
            _states = styleDatas.ToDictionary(x => x.State, x => x.SoundID);
        }

        private async void Start()
        {
            await UniTask.NextFrame();
            await UniTask.NextFrame();
            _initialized = true;
        }

        public UniTask AddState(string state, int priority = 0)
        {
            if (!_initialized)
                return UniTask.CompletedTask;
            if (_states.TryGetValue(state, out SoundID soundID))
            {
                if (_audioPlayer != null && _audioPlayer.IsPlaying) _audioPlayer.Stop();
                if (soundID.IsValid())
                    _audioPlayer = BroAudio.Play(soundID);
                if (!_currentStates.Contains(state))
                    _currentStates.Add(state);
            }

            return UniTask.CompletedTask;
        }

        public UniTask RemoveState(string state)
        {
            if (_currentStates.Count <= 0 || !_currentStates.Contains(state) || !_initialized) return UniTask.CompletedTask;
            _currentStates.Remove(state);
            if (_currentStates.Count == 0)
            {
                if (_audioPlayer != null && _audioPlayer.IsPlaying) _audioPlayer.Stop();
                if (defaultState != null && defaultState.SoundID.IsValid())
                    _audioPlayer = BroAudio.Play(defaultState.SoundID);
            }

            return UniTask.CompletedTask;
        }

        public UniTask ClearStates() => UniTask.CompletedTask;
    }

    [Serializable]
    public class SoundStyleData
    {
        public string State = "default";
        public SoundID SoundID;
    }
}
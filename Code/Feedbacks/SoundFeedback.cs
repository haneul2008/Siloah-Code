using Ami.BroAudio;
using UnityEngine;

namespace Feedbacks
{
    public class SoundFeedback : Feedback
    {
        [Header("Sound Data")]
        [SerializeField] private SoundID soundID;
        
        [Header("Play Point")]
        [SerializeField] private bool isUsePlayPoint;
        [SerializeField] private Transform soundPlayPoint;
        [SerializeField] private bool ignoreTimeScalePitch;
        
        private IAudioPlayer _audioPlayer;
        
        public override void PlayFeedback()
        {
            _audioPlayer = isUsePlayPoint
                ? BroAudio.Play(soundID, soundPlayPoint?.position ?? Vector3.zero)
                : BroAudio.Play(soundID);

            if (!ignoreTimeScalePitch)
                _audioPlayer.OnUpdate(player => player.SetPitch(Time.timeScale));
        }

        public override void StopFeedback()
        {
            if(_audioPlayer?.IsPlaying ?? false)
                _audioPlayer.Stop();
        }
    }
}

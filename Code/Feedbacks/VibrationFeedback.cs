using System.Collections;
using Feedbacks;
using Lofelt.NiceVibrations;
using UnityEngine;

namespace Code.Feedbacks
{
    public class VibrationFeedback : Feedback
    {
        [SerializeField] private HapticClip hapticClip;
        [SerializeField, Range(0f, 1f)] private float strength = 1f;
        [SerializeField, Min(0f)] private float maxDuration;
        [SerializeField] private bool stopOnDisable = true;

        private static uint _playbackSequence;
        private uint _ownedSequence;
        private bool _ownsPlayback;
        private Coroutine _stopRoutine;
        
        public override void PlayFeedback()
        {
            if (!isActiveAndEnabled || hapticClip == null || strength <= 0f)
                return;

            CancelStopRoutine();
            PlayClip(hapticClip, strength);
            _ownedSequence = _playbackSequence;
            _ownsPlayback = true;

            if (maxDuration > 0f)
                _stopRoutine = StartCoroutine(StopAfterDuration(_ownedSequence));
        }

        public static void PlayClip(HapticClip clip, float level = 1f)
        {
            if (clip == null || level <= 0f)
                return;

            ++_playbackSequence;
            HapticController.Load(clip);
            HapticController.clipLevel = Mathf.Clamp01(level);
            HapticController.Play();
        }

        public override void StopFeedback()
        {
            if (!stopOnDisable && !gameObject.activeInHierarchy)
            {
                // 수집 직후 비활성화되는 일회성 오브젝트는 전역 햅틱의 자연 종료를 허용한다.
                _stopRoutine = null;
                _ownsPlayback = false;
                return;
            }

            CancelStopRoutine();

            if (!_ownsPlayback || _ownedSequence != _playbackSequence)
            {
                _ownsPlayback = false;
                return;
            }

            _ownsPlayback = false;
            ++_playbackSequence;
            HapticController.Stop();
        }

        private IEnumerator StopAfterDuration(uint sequence)
        {
            yield return new WaitForSecondsRealtime(maxDuration);
            _stopRoutine = null;

            if (sequence != _playbackSequence)
            {
                _ownsPlayback = false;
                yield break;
            }

            _ownsPlayback = false;
            ++_playbackSequence;
            HapticController.Stop();
        }

        private void CancelStopRoutine()
        {
            if (_stopRoutine == null)
                return;

            StopCoroutine(_stopRoutine);
            _stopRoutine = null;
        }
        
        #if UNITY_EDITOR
        [ContextMenu("Test")]
        public void Test()
        {
            PlayFeedback();
        }
        #endif
    }
}

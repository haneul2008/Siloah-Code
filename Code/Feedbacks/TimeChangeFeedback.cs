using System;
using DG.Tweening;
using Feedbacks;
using UnityEngine;

namespace Code.Feedbacks
{
    public class TimeChangeFeedback : Feedback
    {
        [SerializeField] private float delayTime;
        [SerializeField] private float enterTime;
        [SerializeField] private float timeScale;
        
        
        public override void PlayFeedback()
        {
            ChangeTime();
        }

        private async void ChangeTime()
        {
            try
            {
                await Awaitable.WaitForSecondsAsync(delayTime);
            
                DOTween.To(() => Time.timeScale, x => Time.timeScale = x, timeScale, enterTime).SetUpdate(true);
            }
            catch (Exception e)
            {
                Debug.Log(e);
            }
        }

        public override void StopFeedback()
        {
            
        }
    }
}
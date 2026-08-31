using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Feedbacks
{
    public class FeedbackPlayer : MonoBehaviour
    {
        [SerializeField] private bool includeChildren;
        
        private List<Feedback> _feedbackToPlay; 

        private void Awake()
        {
            if(includeChildren)
                _feedbackToPlay = GetComponentsInChildren<Feedback>().ToList();
            else
                _feedbackToPlay = GetComponents<Feedback>().ToList();
        }

        public void PlayFeedbacks()
        {
            StopFeedbacks();
            _feedbackToPlay.ForEach(f => f.PlayFeedback());
        }

        public void StopFeedbacks()
        {
            _feedbackToPlay.ForEach(f => f.StopFeedback());
        }
    }
}
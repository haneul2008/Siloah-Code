using System;
using System.Collections.Generic;
using System.Linq;
using Code.Modules;
using Feedbacks;
using UnityEngine;

namespace Code.Feedbacks
{
    public class FeedbackModule : MonoBehaviour, IModule
    {
        private Dictionary<string, FeedbackPlayer> _feedbackPlayers = new Dictionary<string, FeedbackPlayer>();
        private ModuleOwner _owner;

        public void Initialize(ModuleOwner owner)
        {
            _owner = owner;
            _feedbackPlayers = owner.GetComponentsInChildren<FeedbackPlayer>().ToDictionary(
                player => player.gameObject.name,
                player =>
                {
                    player.Initialize();
                    return player;
                }
                );
        }

        public void PlayFeedback(string feedbackName)
        {
            FeedbackPlayer player = _feedbackPlayers.GetValueOrDefault(feedbackName);

            if (player == null)
            {
                Debug.LogWarning($"Feedback player is null : {feedbackName}");
                return;
            }
            
            player.PlayFeedbacks();
        }
    }
}
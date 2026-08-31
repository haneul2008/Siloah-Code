using System;
using System.Collections.Generic;
using System.Linq;
using Code.Modules;
using UnityEngine;

namespace Code.Feedbacks
{
    [Serializable]
    public class FootStepSoundMatchData
    {
        public string walkSoundName;
        public string runSoundName;
        public string tagName;
    }
    
    public class FoodStepSoundControlModule : MonoBehaviour, IModule
    {
        [SerializeField] private List<FootStepSoundMatchData> footStepSoundMatches;
        [SerializeField] private Transform footPointTrm;
        [SerializeField] private LayerMask groundLayer;
        
        private LongSoundControlModule _longSoundController;
        private Dictionary<string, FootStepSoundMatchData> _footStepDict;
        private string _currentStepSoundName;
        
        
        public void Initialize(ModuleOwner owner)
        {
            _longSoundController = owner.GetModule<LongSoundControlModule>();
            
            _footStepDict = footStepSoundMatches.ToDictionary(data => data.tagName);
        }

        public void PlayFootstepSound(bool isRunSound = false)
        {
            if (Physics.Raycast(footPointTrm.position, Vector3.down, out var hit, 10, groundLayer))
            {
                string groundTag = hit.collider.tag;
                
                if (_footStepDict.TryGetValue(groundTag, out var soundData))
                {
                    string targetName = isRunSound ? soundData.runSoundName : soundData.walkSoundName;
                    
                    if (targetName.Equals(_currentStepSoundName)) return;

                    StopFootstepSound();
                    _currentStepSoundName = targetName;
                    _longSoundController.PlaySound(targetName);
                }
            }
        }

        public void StopFootstepSound()
        {
            if(string.IsNullOrEmpty(_currentStepSoundName)) return;
            _longSoundController.StopSound(_currentStepSoundName);
            _currentStepSoundName = null;
        }
    }
}
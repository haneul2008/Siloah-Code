using System;
using System.Collections;
using UnityEngine;
using Feedbacks;

namespace Code.Feedbacks
{
    public class WaitForObjectActiveFeedback : Feedback
    {
        [SerializeField] private float waitForTime = 120f;
        [SerializeField] private GameObject[] targetObjects;

        [Header("Initialize")] 
        [SerializeField] private bool startObjectActive = false;
        [SerializeField] private bool disableOnStop = true;

        private Coroutine _waitForObjectCoroutine;

        private void Start()
        {
            SetObjectActive(startObjectActive);
        }

        public override void PlayFeedback()
        {
            if (_waitForObjectCoroutine != null)
            {
                StopCoroutine(_waitForObjectCoroutine);
                _waitForObjectCoroutine = null;
            }
            
            _waitForObjectCoroutine = StartCoroutine(WaitForSpawnCoroutine());
        }
        
        public override void StopFeedback()
        {
            if (_waitForObjectCoroutine != null)
            {
                StopCoroutine(_waitForObjectCoroutine);
                _waitForObjectCoroutine = null;
            }
            
            if(disableOnStop)
                SetObjectActive(false);
        }

        private IEnumerator WaitForSpawnCoroutine()
        {
            yield return new WaitForSeconds(waitForTime);

            SetObjectActive(true);
        }

        private void SetObjectActive(bool active)
        {
            foreach (var obj in targetObjects)
            {
                obj?.SetActive(active);
            }
        }
    }
}
using UnityEngine;

namespace Code.Tests
{
    public class TimeScaleTester : MonoBehaviour
    {
        [SerializeField] private float time;

        [ContextMenu("Apply Time")]
        public void ApplyTime()
        {
            Time.timeScale = time;
        }
        
        [ContextMenu("Set 1f")]
        public void SetDefaultTimeScale()
        {
            Time.timeScale = 1f;
        }
    }
}
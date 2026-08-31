using System;
using Cysharp.Threading.Tasks;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace Code.UI.Visual
{
    public class UIAnimation : MonoBehaviour
    {
        [SerializeField] private Image animationImage;
        [SerializeField] private Sprite[]  animationSprites;
        [SerializeField] private int fps;

        private int _frame = 0;
        private bool _isPlaying;
        
        public UnityEvent OnAnimationPlay;
        public UnityEvent OnAnimationPause;
        public async void PlayAnimation()
        {
            _isPlaying = true;
            OnAnimationPlay?.Invoke();
            while (_isPlaying)
            {
                animationImage.sprite = animationSprites[_frame++ % animationSprites.Length];
                await UniTask.WaitForSeconds(1f / fps, true);
            }
        }

        private void OnDisable()
        {
            _isPlaying = false;
        }

        public void StopAnimation()
        {
            _isPlaying = false;
            OnAnimationPause?.Invoke();
        }
    }
}

using System.Threading;
using Code.Setting;
using Cysharp.Threading.Tasks;
using TMPro;
using UnityEngine;

namespace Code.UI.InGame.Setting
{
    public class DisplayConfirmor : Confirmor
    {
        [SerializeField] private TextMeshProUGUI revertTimer;
        [SerializeField] private int delayUntilCancel;

        private string _timerFormat;
        private int _timer;
        private bool _isTimerGoing;

        private CancellationToken _timerToken;

        private void Awake()
        {
            _timerFormat = revertTimer.text;
        }

        public async UniTask<bool> ApplySetting(bool fullScreen, ResolutionType resolution)
        {
            DisplaySizeChanger.ChangeDisplaySize(fullScreen, resolution);
            return await TryConfirm();
        }

        protected override void ResetCondition()
        {
            base.ResetCondition();
            _timer = 0;
        }

        protected override UniTask GetAdditionalCondition()
        {
            _timer = delayUntilCancel;
            Timer();

            var time = UniTask.WaitUntil(() => _timer <= 0);

            return time;
        }

        private async void Timer()
        {
            if (_isTimerGoing) return;
            _isTimerGoing = true;
            
            while (_timer > 0)
            {
                revertTimer.text = string.Format(_timerFormat, _timer);
                await UniTask.WaitForSeconds(1, true);
                _timer--;
            }
            
            _isTimerGoing = false;
        }
    }
}
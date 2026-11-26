using Ami.BroAudio;
using DG.Tweening;
using EventSystem;
using GondrLib.ObjectPool.RunTime;
using UnityEngine;

namespace Code.Enemies.Core.Addon
{
    [CreateAssetMenu(fileName = "JewelGolemAddonSO", menuName = "SO/Enemy/Addon/JewelGolemAddonSO", order = 0)]
    public class JewelGolemDeadAddonSO : EnemyAddonSO
    {
        [SerializeField] private GameEventChannelSO feedbackChannel;
        [SerializeField] private PoolItemSO deadEffectItem;
        [SerializeField] private SoundID deadSoundID;
        [SerializeField] private float minDeadTime, maxDeadTime;
        [SerializeField] private Vector3 effectPos;

        private float _duration;
        private float _timer;
        
        public override void ActiveAddon(Enemy owner)
        {
            base.ActiveAddon(owner);
            
            _timer = 0;
            _duration = Random.Range(minDeadTime, maxDeadTime);
        }

        public override void UpdateAddon()
        {
            _timer += Time.deltaTime;
            
            if (_duration <= _timer)
            {
                _owner.transform.DOPunchScale(-Vector3.one * 0.23f, 0.18f).SetEase(Ease.InSine).OnComplete(Destroy);
                _timer = 0;
            }
        }

        private void Destroy()
        {
            var evt = FeedbackEvents.EffectFeedbackEvent.Initializer(
                deadEffectItem, _owner.transform.position + effectPos, Quaternion.identity);
            feedbackChannel.RaiseEvent(evt);
                
            _owner.DestroySelf();
        }

        public override void Deactivate()
        {
            
        }
    }
}
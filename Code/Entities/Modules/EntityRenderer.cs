using DependencyInjection.Runtime;
using System;
using System.Threading.Tasks;
using Code.Contexts.Summons;
using Code.ETC;
using Code.Modules;
using DG.Tweening;
using GondrLib.ObjectPool.RunTime;
using UnityEngine;
using Work.Common.Core.GondrLib.ObjectPool.RunTime;

namespace Code.Entities.Modules
{
    public class EntityRenderer : MonoBehaviour, IModule
    {
        [Inject] private PoolManagerMono _poolManager;

        [field:SerializeField] public bool IsFacingRight { get; private set; }
        
        [field: SerializeField] public SpriteRenderer Visual { get; private set; }
        
        [SerializeField] private bool isLookRight;
        
        private Tween _fadeTween;
        private Tween _colorFlashTween;
        private object _colorFlashOwner;
        private Color _colorBeforeFlash;
        
        public ModuleOwner Owner { get; private set; }
        public Material Material { get; private set; }

        public Color Color
        {
            get => Visual.color;
            set
            {
                StopColorFlash();
                Visual.color = value;
            }
        } 

        public Sprite Sprite
        {
            get => Visual.sprite;
            set => Visual.sprite = value;
        }
        
        public virtual void Initialize(ModuleOwner owner)
        {
            StopColorFlash();
            Owner = owner;
            Material = Visual.material;
            IsFacingRight = isLookRight;
        }

        protected virtual void OnDestroy()
        {
            StopColorFlash();
            _fadeTween?.Kill();
        }
        public void PlayColorFlash(object source, Color color, float duration, int loops = 2)
        {
            StopColorFlash();
            if (Visual == null || !isActiveAndEnabled || duration <= 0f || loops <= 0)
                return;

            _colorBeforeFlash = Visual.color;
            _colorFlashOwner = source;
            Tween tween = Visual.DOColor(color, duration).SetLoops(loops, LoopType.Yoyo).SetAutoKill(true);
            _colorFlashTween = tween;
            tween.OnKill(() =>
            {
                if (!ReferenceEquals(_colorFlashTween, tween)) return;
                _colorFlashTween = null;
                _colorFlashOwner = null;
                if (Visual != null)
                    Visual.color = _colorBeforeFlash;
            });
        }

        public void StopColorFlash(object source)
        {
            if (ReferenceEquals(_colorFlashOwner, source))
                StopColorFlash();
        }

        private void StopColorFlash()
        {
            if (_colorFlashTween == null) return;

            Tween tween = _colorFlashTween;
            _colorFlashTween = null;
            _colorFlashOwner = null;
            tween.Kill();
            if (Visual != null)
                Visual.color = _colorBeforeFlash;
        }

        public virtual void SetFacingRight(bool isRight)
        {
            float currentYAngle = Owner.transform.eulerAngles.y;
            float targetYAngle = isRight == isLookRight ? 0 : 180; // 기본 스프라이트가 오른쪽을 보고 있냐에 따라 비교 값 계산

            if (Mathf.Approximately(currentYAngle, targetYAngle) == false)
            {
                Owner.transform.eulerAngles = new Vector3(0, targetYAngle, 0);
                IsFacingRight = isRight;
            }
        }

        public virtual void CreateAfterImage(PoolItemSO item, AfterImageContext context, bool useCurrentSprite = false, bool useCurrentFlip = false)
        {
            if(useCurrentSprite)
                context.Sprite = Visual.sprite;
            
            if(useCurrentFlip)
                context.IsFacingRight = isLookRight ? !IsFacingRight : IsFacingRight;
            
            AfterImage afterImage = _poolManager.Pop<AfterImage>(item);
            afterImage.SetUp(context);
        }

        public virtual void Fade(float endValue, float duration, Action onComplete = null)
        {
            _fadeTween?.Complete();
            _fadeTween = Visual.DOFade(endValue, duration).OnComplete(() => onComplete?.Invoke());
        }
        
        public virtual async Task StartDestroyEffect()
        {
            await Awaitable.WaitForSecondsAsync(0.4f);
            
            for (int i = 0; i < 2; i++)
            {
                Visual.enabled = false;
                await Awaitable.WaitForSecondsAsync(0.13f);
                Visual.enabled = true;
                await Awaitable.WaitForSecondsAsync(0.13f);
            }
            Visual.enabled = false;
        }
    }
}

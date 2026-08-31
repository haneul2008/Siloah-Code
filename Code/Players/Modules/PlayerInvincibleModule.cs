using System.Collections;
using Code.Entities.Modules;
using Code.Modules;
using DG.Tweening;
using UnityEngine;

namespace Code.Players.Modules
{
    public class PlayerInvincibleModule : MonoBehaviour, IModule
    {
        private int _invincibleLayer;
        private int _PlayerLayer;
        
        [SerializeField] private float duration = 1f;
        [SerializeField] private int count;
        [SerializeField] private Color invincibleColor;

        private EntityRenderer _renderer;
        private GameObject _player;
        private Coroutine _invincibleCoroutine;

        private Color _defaultColor;
        
        public void Initialize(ModuleOwner owner)
        {
            _invincibleLayer = LayerMask.NameToLayer("DashState");
            _PlayerLayer = LayerMask.NameToLayer("Player");
            
            _renderer = owner.GetModule<EntityRenderer>();
            _player = owner.gameObject;
        }

        public void StartInvincible()
        {
            if (_invincibleCoroutine != null)
            {
                StopCoroutine(_invincibleCoroutine);
                _invincibleCoroutine = null;
                SetLayer(_PlayerLayer);
                _renderer.visual.enabled = true;
                _renderer.Color = _defaultColor;
            }
            
            if (gameObject.activeInHierarchy && enabled)
                _invincibleCoroutine = StartCoroutine(StartInvincibleCoroutine());
        }

        private IEnumerator StartInvincibleCoroutine()
        {
            _defaultColor = _renderer.Color;
            SetLayer(_invincibleLayer);
            // _renderer.Color = invincibleColor;
            
            float time = duration/count;
            
            _renderer.visual.DOColor(invincibleColor, time).SetLoops(count, LoopType.Yoyo).OnComplete(() =>
            {
                _renderer.Color = _defaultColor;
            });
            yield return new WaitForSeconds(duration);
            
            /*for (int i = 0; i < count; i++)
            {
                _renderer.visual.enabled = !_renderer.visual.enabled;
                yield return new WaitForSeconds(time);
            }*/
            
            _renderer.visual.enabled = true;
            _renderer.Color = _defaultColor;
            SetLayer(_PlayerLayer);
        }

        private void SetLayer(int layer)
        {
            _player.layer = layer;
        }
    }
}
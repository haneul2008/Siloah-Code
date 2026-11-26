using System.Collections;
using Code.Entities.Modules;
using Code.Modules;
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
                _renderer.Visual.enabled = true;
                _renderer.StopColorFlash(this);
            }
            
            if (gameObject.activeInHierarchy && enabled)
                _invincibleCoroutine = StartCoroutine(StartInvincibleCoroutine());
        }

        private IEnumerator StartInvincibleCoroutine()
        {
            SetLayer(_invincibleLayer);
            if (count > 0)
                _renderer.PlayColorFlash(this, invincibleColor, duration / count, count);
            yield return new WaitForSeconds(duration);
            
            _renderer.Visual.enabled = true;
            _renderer.StopColorFlash(this);
            SetLayer(_PlayerLayer);
            _invincibleCoroutine = null;
        }

        private void OnDisable()
        {
            if (_invincibleCoroutine != null)
            {
                StopCoroutine(_invincibleCoroutine);
                if (_player != null)
                    SetLayer(_PlayerLayer);
            }
            _invincibleCoroutine = null;
            if (_renderer != null)
                _renderer.StopColorFlash(this);
        }

        private void SetLayer(int layer)
        {
            _player.layer = layer;
        }
    }
}

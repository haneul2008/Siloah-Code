using Code.UI.Visual;
using Cysharp.Threading.Tasks;
using DG.Tweening;
using UnityEngine;

namespace Code.UI.InGame.Map
{
    public class MapPawn : MonoBehaviour
    {
        [SerializeField] private Ease ease;
        [SerializeField] private float duration;

        private Tweener _moveTweener;
        
        public async void MoveTo(Vector2 position)
        {
            _moveTweener?.Kill();
            
            _moveTweener = transform.DOMove(position, duration).SetEase(ease);
            await _moveTweener.AsyncWaitForCompletion();
            transform.position = position;
        }
    }
}
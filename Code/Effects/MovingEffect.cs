using System;
using System.Collections;
using DG.Tweening;
using UnityEngine;

namespace Code.Effects
{
    [Serializable]
    public struct MoveTarget
    {
        public Transform targetTrm;
        public Vector3 point;
        public float speed;

        public void SetPoint(Vector3 point) => this.point = point;
    }

    public class MovingEffect : PlayParticleVFX
    {
        [SerializeField] private MoveTarget[] moveTargets;
        [SerializeField] private Ease ease;
        [SerializeField] private bool isLocal;

        private Sequence _seq;

        public override void PlayVFX(Vector3 position, Quaternion rotation)
        {
            if (isOnPosition == false)
                transform.position = position;
            if (lockRotation == false)
                transform.rotation = rotation;

            _particle?.Play();

            _seq = DOTween.Sequence();

            Vector3 nextStartPos = isLocal ? transform.localPosition : transform.position;

            for (int i = 0; i < moveTargets.Length; i++)
            {
                if (moveTargets[i].targetTrm != null)
                {
                    Vector3 pos = isLocal 
                        ? transform.localPosition + moveTargets[i].targetTrm.localPosition
                        : moveTargets[i].targetTrm.position;
                    
                    moveTargets[i].SetPoint(pos);
                }

                Vector3 point = moveTargets[i].point;

                float distance = Vector3.Distance(nextStartPos, point);
                float duration = distance / moveTargets[i].speed;

                if (isLocal)
                    _seq.Append(transform.DOLocalMove(point, duration).SetEase(ease));
                else
                    _seq.Append(transform.DOMove(point, duration).SetEase(ease));

                nextStartPos = point;
            }
        }

        public override void StopVFX()
        {
            base.StopVFX();

            _seq?.Kill();
        }

        private void OnDestroy()
        {
            _seq?.Kill();
        }
    }
}
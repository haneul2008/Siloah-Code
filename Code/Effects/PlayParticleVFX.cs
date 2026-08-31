using UnityEngine;

namespace Code.Effects
{
    public class PlayParticleVFX : MonoBehaviour, IPlayableVFX
    {
        [field: SerializeField] public string VFXName { get; private set; }
        [SerializeField] protected bool isOnPosition;
        [SerializeField] protected bool lockRotation;
        [SerializeField] private bool isStopAndClear = true;

        protected ParticleSystem _particle;

        protected virtual void Awake()
        {
            _particle = GetComponent<ParticleSystem>();
        }

        public virtual void PlayVFX(Vector3 position, Quaternion rotation)
        {
            if (isOnPosition == false)
                transform.position = position;
            if (lockRotation == false)
                transform.rotation = rotation;

            _particle?.Play(true);
        }

        public void SetUseUnscaledTime(bool useUnscaledTime)
        {
            if (_particle == null)
                _particle = GetComponent<ParticleSystem>();

            if (_particle == null)
                return;

            ParticleSystem.MainModule main = _particle.main;
            main.useUnscaledTime = useUnscaledTime;
        }

        public virtual void StopVFX()
        {
            if (_particle == null)
                print(_particle.name);

            ParticleSystemStopBehavior stopBehavior = isStopAndClear
                ? ParticleSystemStopBehavior.StopEmittingAndClear
                : ParticleSystemStopBehavior.StopEmitting;
            
            _particle?.Stop(true, stopBehavior);
        }

        public void SoftStopVFX()
        {
            _particle?.Stop(true);
        }

        private void OnValidate()
        {
            if (string.IsNullOrEmpty(VFXName) == false)
                gameObject.name = VFXName;
        }
    }
}

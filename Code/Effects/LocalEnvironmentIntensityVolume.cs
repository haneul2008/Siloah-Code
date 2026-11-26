using UnityEngine;
using UnityEngine.SceneManagement;

namespace Code.Effects
{
    [AddComponentMenu("Project/Lighting/Local Environment Reflection Intensity Volume")]
    [DisallowMultipleComponent]
    [RequireComponent(typeof(Collider))]
    public sealed class LocalEnvironmentIntensityVolume : MonoBehaviour
    {
        private const float InsideTolerance = 0.000001f;

        [Header("Target")]
        [Tooltip("The position used to evaluate the volume. If left empty, the Main Camera is used.")]
        [SerializeField] private Transform volumeTrigger;

        [Header("Environment Reflections Intensity")]
        [SerializeField, Range(0f, 1f)] private float outsideIntensity = 1f;
        [SerializeField, Range(0f, 1f)] private float insideIntensity;

        [Header("Blending")]
        [Tooltip("Distance outside the Collider over which the intensity is blended.")]
        [SerializeField, Min(0f)] private float blendDistance = 2f;

        private Collider _volumeCollider;
        private Camera _mainCamera;
        private float _reflectionIntensityBeforeEnable;
        private bool _hasAppliedReflectionIntensity;

        public float CurrentInfluence { get; private set; }

        private void Awake()
        {
            CacheCollider();
        }

        private void OnEnable()
        {
            _reflectionIntensityBeforeEnable = RenderSettings.reflectionIntensity;
            ApplyReflectionIntensity();
        }

        private void LateUpdate()
        {
            ApplyReflectionIntensity();
        }

        private void OnDisable()
        {
            if (!Application.isPlaying || !_hasAppliedReflectionIntensity ||
                gameObject.scene != SceneManager.GetActiveScene())
                return;

            RenderSettings.reflectionIntensity = _reflectionIntensityBeforeEnable;
            _hasAppliedReflectionIntensity = false;
            CurrentInfluence = 0f;
        }

        private void CacheCollider()
        {
            if (_volumeCollider == null)
                _volumeCollider = GetComponent<Collider>();
        }

        private void ApplyReflectionIntensity()
        {
            CacheCollider();

            Transform trigger = ResolveVolumeTrigger();
            if (trigger == null)
                return;

            if (_volumeCollider == null || !_volumeCollider.enabled)
            {
                SetReflectionIntensity(outsideIntensity, 0f);
                return;
            }

            Vector3 triggerPosition = trigger.position;
            Vector3 closestPoint = _volumeCollider.ClosestPoint(triggerPosition);
            float squaredDistance = (closestPoint - triggerPosition).sqrMagnitude;

            float influence = CalculateInfluence(squaredDistance);
            float intensity = Mathf.Lerp(outsideIntensity, insideIntensity, influence);
            SetReflectionIntensity(intensity, influence);
        }

        private Transform ResolveVolumeTrigger()
        {
            if (volumeTrigger != null)
                return volumeTrigger;

            if (_mainCamera == null || !_mainCamera.isActiveAndEnabled)
                _mainCamera = Camera.main;

            return _mainCamera != null ? _mainCamera.transform : null;
        }

        private float CalculateInfluence(float squaredDistance)
        {
            if (squaredDistance <= InsideTolerance)
                return 1f;

            if (blendDistance <= 0f)
                return 0f;

            float squaredBlendDistance = blendDistance * blendDistance;
            return 1f - Mathf.Clamp01(squaredDistance / squaredBlendDistance);
        }

        private void SetReflectionIntensity(float intensity, float influence)
        {
            RenderSettings.reflectionIntensity = intensity;
            CurrentInfluence = influence;
            _hasAppliedReflectionIntensity = true;
        }

#if UNITY_EDITOR
        private void OnValidate()
        {
            blendDistance = Mathf.Max(0f, blendDistance);
            CacheCollider();
        }
#endif
    }
}

using System.Collections.Generic;
using Code.Utility.Properties;
using UnityEngine;
using UnityEngine.Rendering;
using Unity.Profiling;

namespace Code.Entities.Modules
{
    /// <summary>
    /// Sorting Layer → Order → Instance ID 순서로 카메라 방향 깊이 보정
    /// </summary>
    [ExecuteAlways]
    [DisallowMultipleComponent]
    [RequireComponent(typeof(SpriteRenderer))]
    public sealed class SpriteSortingDepthBias : MonoBehaviour
    {
        [SerializeField] private PropertyDataSO spriteDepthBiasProperty;
        private static readonly Dictionary<int, SpriteSortingDepthBias> Members = new Dictionary<int, SpriteSortingDepthBias>();
        private static readonly List<SpriteSortingDepthBias> SortedMembers = new List<SpriteSortingDepthBias>();
        private static readonly HashSet<SpriteSortingDepthBias> Pending = new HashSet<SpriteSortingDepthBias>();
        private static readonly System.Comparison<SpriteSortingDepthBias> ComparePriority = Compare;
        private static readonly ProfilerMarker RebuildMarker = new ProfilerMarker("SpriteSortingDepthBias.Rebuild");
        private static readonly System.Action<ScriptableRenderContext, List<Camera>> RenderCallback = BeforeRendering;
        private static bool _prioritiesDirty;
        private static int _lastProcessedFrame = -1;
        private static bool _callbacksRegistered;

        //월드 단위 보정.
        private const float DepthStep = 0.0002f;

        private SpriteRenderer _renderer;
        private MaterialPropertyBlock _properties;
        private int _layerValue;
        private int _order;
        private float _bias;
        private int? _propertyHash;
        private int _rendererId;

        private void OnEnable() => RequestRefresh();

        private void OnDisable() => Unregister();

        private void Unregister()
        {
            if (!Members.Remove(_rendererId)) return;
            
            Pending.Remove(this);
            ApplyBias(0f, true);
            
            _propertyHash = null;
            _prioritiesDirty = true;
            
            if (Members.Count != 0) return;
            
            SortedMembers.Clear();
            Pending.Clear();
            _prioritiesDirty = false;
            
            StopRendering();
        }

        /// <summary>
        /// 런타임 Sorting/Material/PropertyData 또는 프로퍼티 블록 변경 후 호출
        /// 요청은 렌더링 직전에 모아서 처리됨
        /// </summary>
        public void RequestRefresh()
        {
            if (!isActiveAndEnabled) return;
            if (spriteDepthBiasProperty == null)
            {
                Unregister();
                return;
            }

            if (_renderer == null) 
                _renderer = GetComponent<SpriteRenderer>();
            
            _rendererId = _renderer.GetInstanceID();
            _properties ??= new MaterialPropertyBlock();
            
            if (Members.TryAdd(_rendererId, this)) 
                _prioritiesDirty = true;
            
            if (!_callbacksRegistered)
            {
                RenderPipelineManager.beginContextRendering += RenderCallback;
                _callbacksRegistered = true;
            }
            
            Pending.Add(this);
        }

        private static void StopRendering()
        {
            if (!_callbacksRegistered) return;
            RenderPipelineManager.beginContextRendering -= RenderCallback;
            _callbacksRegistered = false;
        }

        public static void NotifyRendererChanged(Renderer renderer)
        {
            if (renderer != null && Members.TryGetValue(renderer.GetInstanceID(), out var member))
                member.RequestRefresh();
        }

        private static void BeforeRendering(ScriptableRenderContext context, List<Camera> cameras)
        {
            if (Members.Count == 0) return;
            if (Application.isPlaying && _lastProcessedFrame == Time.frameCount) return;
            
            if (!_prioritiesDirty && Pending.Count == 0) return;
            
            _lastProcessedFrame = Time.frameCount;

            foreach (var member in Pending)
            {
                if (member.spriteDepthBiasProperty == null)
                {
                    member.ApplyBias(0f, true);
                    member._propertyHash = null;
                    Members.Remove(member._rendererId);
                    _prioritiesDirty = true;
                    continue;
                }
                _prioritiesDirty |= member.ReadSortingKey();
            }
            
            if (_prioritiesDirty) 
                RebuildPriorities();
            else
            {
                foreach (var member in Pending)
                {
                    member.ApplyBias(member._bias, true);
                }
            }
            
            Pending.Clear();
            _prioritiesDirty = false;
            if (Members.Count == 0) StopRendering();
        }

        private bool ReadSortingKey()
        {
            int layer = SortingLayer.GetLayerValueFromID(_renderer.sortingLayerID);
            int order = _renderer.sortingOrder;
            Material material = _renderer.sharedMaterial;
            
            int? propertyHash = spriteDepthBiasProperty != null && material != null &&
                                material.HasProperty(spriteDepthBiasProperty.propertyHash)
                ? spriteDepthBiasProperty.propertyHash : null;
            
            bool changed = layer != _layerValue || order != _order || propertyHash != _propertyHash;

            // 기존에 사용하던 프로퍼티 초기화
            if (propertyHash != _propertyHash) 
                ApplyBias(0f, true);
            
            _propertyHash = propertyHash;
            _layerValue = layer;
            _order = order;
            
            return changed;
        }

        private static void RebuildPriorities()
        {
            using var scope = RebuildMarker.Auto();
            SortedMembers.Clear();
            foreach (SpriteSortingDepthBias member in Members.Values)
            {
                if (member == null || member._renderer == null) continue;
                if (member._propertyHash.HasValue) SortedMembers.Add(member);
            }

            SortedMembers.Sort(ComparePriority);

            for (int i = 0; i < SortedMembers.Count; i++)
            {
                SpriteSortingDepthBias current = SortedMembers[i];
                current.ApplyBias(i * DepthStep, Pending.Contains(current));
            }
        }

        private static int Compare(SpriteSortingDepthBias a, SpriteSortingDepthBias b)
        {
            int layer = a._layerValue.CompareTo(b._layerValue);
            if (layer != 0) return layer;
            int order = a._order.CompareTo(b._order);
            
            return order != 0 ? order : a._rendererId.CompareTo(b._rendererId);
        }

        private void ApplyBias(float bias, bool force = false)
        {
            if (_renderer == null 
                || !_propertyHash.HasValue 
                || (!force && Mathf.Approximately(_bias, bias))) 
                return;
            
            _bias = bias;
            _renderer.GetPropertyBlock(_properties);
            
            if (Mathf.Approximately(_properties.GetFloat(_propertyHash.Value), bias)) 
                return;
            
            _properties.SetFloat(_propertyHash.Value, bias);
            _renderer.SetPropertyBlock(_properties);
        }

#if UNITY_EDITOR
        // 미등록 객체의 Inspector 재연결도 감지해야 하므로 에디터 수명 동안 관찰
        // changesPublished는 메인 스레드에서 처리
        [UnityEditor.InitializeOnLoadMethod]
        private static void ObserveEditorChanges()
        {
            StopObservingEditorChanges();
            UnityEditor.ObjectChangeEvents.changesPublished += OnEditorChanges;
            UnityEditor.EditorApplication.playModeStateChanged += OnPlayModeChanged;
            UnityEditor.AssemblyReloadEvents.beforeAssemblyReload += StopObservingEditorChanges;
            UnityEditor.AssemblyReloadEvents.beforeAssemblyReload += StopRendering;
            UnityEditor.EditorApplication.quitting += StopObservingEditorChanges;
            UnityEditor.EditorApplication.quitting += StopRendering;
        }

        private static void StopObservingEditorChanges()
        {
            UnityEditor.ObjectChangeEvents.changesPublished -= OnEditorChanges;
            UnityEditor.EditorApplication.playModeStateChanged -= OnPlayModeChanged;
            UnityEditor.AssemblyReloadEvents.beforeAssemblyReload -= StopObservingEditorChanges;
            UnityEditor.AssemblyReloadEvents.beforeAssemblyReload -= StopRendering;
            UnityEditor.EditorApplication.quitting -= StopObservingEditorChanges;
            UnityEditor.EditorApplication.quitting -= StopRendering;
        }

        private static void OnEditorChanges(ref UnityEditor.ObjectChangeEventStream changes)
        {
            for (int i = 0; i < changes.length; i++)
            {
                if (changes.GetEventType(i) != UnityEditor.ObjectChangeKind.ChangeGameObjectOrComponentProperties) continue;
                changes.GetChangeGameObjectOrComponentPropertiesEvent(i, out var change);
                var target = UnityEditor.EditorUtility.InstanceIDToObject(change.instanceId);
                if (target is SpriteSortingDepthBias member) member.RequestRefresh();
                else if (target is GameObject go && go.TryGetComponent(out SpriteSortingDepthBias component))
                    component.RequestRefresh();
            }
            foreach (var member in Members.Values) Pending.Add(member);
        }

        private static void OnPlayModeChanged(UnityEditor.PlayModeStateChange state)
        {
            _lastProcessedFrame = -1;
            foreach (var member in Members.Values) Pending.Add(member);
        }
#endif
    }
}

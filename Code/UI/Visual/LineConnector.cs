using System;
using System.Collections.Generic;
using Code.UI.InGame.CustomElements.Navigation;
using UnityEngine;
using UnityEngine.UI;

namespace Code.UI.Visual
{
    [RequireComponent(typeof(RectTransform))]
    public class LineConnector : MonoBehaviour
    {
        [SerializeField] private CustomSlotList slots;
        [SerializeField] private RectTransform lineRoot;
        [SerializeField] private float lineThickness = 6f;
        [SerializeField] private Color lineColor = Color.white;
        [SerializeField] private Color inactiveLineColor = new Color(0.35f, 0.6f, 0.7f, 1f);
        [SerializeField] private bool connectInactiveSlotsWhenNeeded = true;

        private readonly List<UILineRenderer> _lineRenderers = new List<UILineRenderer>();
        private readonly List<SlotConnection> _connections = new List<SlotConnection>();
        private readonly Dictionary<Selectable, CustomNaviSlot> _slotBySelectable = new Dictionary<Selectable, CustomNaviSlot>();

        private RectTransform _lineRoot;

        private sealed class SlotConnection
        {
            public SlotConnection(CustomNaviSlot from, CustomNaviSlot to)
            {
                From = from;
                To = to;
            }

            public CustomNaviSlot From { get; }
            public CustomNaviSlot To { get; }
        }

        private void Awake()
        {
            if (slots == null)
            {
                Debug.LogWarning($"[{nameof(LineConnector)}] {nameof(slots)} is not assigned.", this);
                enabled = false;
                return;
            }

            _lineRoot = lineRoot != null ? lineRoot : GetComponent<RectTransform>();
            StretchLineRootToFillParent();
            slots.OnUpdate += HandleSlotUpdate;
        }

        private void Start()
        {
            HandleSlotUpdate();
        }

        private void OnEnable()
        {
            if (slots == null || slots.Slots.Count == 0) return;
            HandleSlotUpdate();
        }

        private void LateUpdate()
        {
            UpdateLinePositions();
        }

        private void OnDestroy()
        {
            if (slots != null)
                slots.OnUpdate -= HandleSlotUpdate;
        }

        private void HandleSlotUpdate()
        {
            ForceNavigationRefresh();
            RebuildSlotMap();
            RebuildConnections();
            UpdateLinePositions();
        }

        private void ForceNavigationRefresh()
        {
            if (slots == null) return;
            slots.UpdateNavigationWithoutNotification();
        }

        private void StretchLineRootToFillParent()
        {
            if (_lineRoot == null) return;
            if (_lineRoot == transform) return;
            if (_lineRoot.parent != transform) return;

            _lineRoot.anchorMin = Vector2.zero;
            _lineRoot.anchorMax = Vector2.one;
            _lineRoot.anchoredPosition = Vector2.zero;
            _lineRoot.sizeDelta = Vector2.zero;
            _lineRoot.offsetMin = Vector2.zero;
            _lineRoot.offsetMax = Vector2.zero;
            _lineRoot.pivot = new Vector2(0.5f, 0.5f);
        }

        private void RebuildSlotMap()
        {
            _slotBySelectable.Clear();
            foreach (var slot in slots.Slots)
            {
                if (slot == null || slot.PointerHandler == null) continue;
                _slotBySelectable[slot.PointerHandler] = slot;
            }
        }

        private void RebuildConnections()
        {
            _connections.Clear();

            var connectedPairs = new HashSet<ulong>();
            foreach (var slot in slots.Slots)
            {
                if (slot == null || !slot.IsActive) continue;

                var navigation = slot.GetNavigation();
                TryAddConnection(slot, navigation.selectOnUp, connectedPairs);
                TryAddConnection(slot, navigation.selectOnDown, connectedPairs);
                TryAddConnection(slot, navigation.selectOnLeft, connectedPairs);
                TryAddConnection(slot, navigation.selectOnRight, connectedPairs);
            }

            BuildFallbackConnections(connectedPairs);

            EnsureLineRenderers(_connections.Count);

            for (var i = 0; i < _lineRenderers.Count; i++)
            {
                var shouldBeActive = i < _connections.Count;
                _lineRenderers[i].gameObject.SetActive(shouldBeActive);
            }

            var activeSlotCount = 0;
            foreach (var slot in slots.Slots)
            {
                if (slot != null && slot.IsActive)
                    activeSlotCount++;
            }

            if (_connections.Count == 0)
            {
                Debug.LogWarning(
                    $"[{nameof(LineConnector)}] No connections were created. List={slots.GetType().Name}, Slots={slots.Slots.Count}, ActiveSlots={activeSlotCount}",
                    this);
            }
        }

        private void TryAddConnection(CustomNaviSlot from, Selectable target, HashSet<ulong> connectedPairs)
        {
            if (target == null) return;
            if (!_slotBySelectable.TryGetValue(target, out var to)) return;
            if (to == null || !to.IsActive || ReferenceEquals(from, to)) return;

            var pairKey = GetPairKey(from, to);
            if (!connectedPairs.Add(pairKey)) return;

            _connections.Add(new SlotConnection(from, to));
        }

        private void BuildFallbackConnections(HashSet<ulong> connectedPairs)
        {
            if (slots is not CustomHorizontalSlotList &&
                slots is not CustomVerticalSlotList &&
                slots is not CustomRadialSlotList)
                return;

            if (connectInactiveSlotsWhenNeeded)
            {
                BuildConnectionsFromSlotOrder(connectedPairs, activeOnly: false);
                return;
            }

            if (_connections.Count > 0)
                return;

            BuildConnectionsFromSlotOrder(connectedPairs, activeOnly: true);
        }

        private bool BuildConnectionsFromSlotOrder(HashSet<ulong> connectedPairs, bool activeOnly)
        {
            CustomNaviSlot previousSlot = null;
            var connectionAdded = false;
            foreach (var slot in slots.Slots)
            {
                if (slot == null) continue;
                if (activeOnly && !slot.IsActive) continue;

                if (previousSlot != null)
                {
                    var pairKey = GetPairKey(previousSlot, slot);
                    if (connectedPairs.Add(pairKey))
                    {
                        _connections.Add(new SlotConnection(previousSlot, slot));
                        connectionAdded = true;
                    }
                }

                previousSlot = slot;
            }

            return connectionAdded;
        }

        private void EnsureLineRenderers(int count)
        {
            while (_lineRenderers.Count < count)
            {
                _lineRenderers.Add(CreateLineRenderer(_lineRenderers.Count));
            }
        }

        private UILineRenderer CreateLineRenderer(int index)
        {
            var lineObject = new GameObject($"Line_{index}", typeof(RectTransform), typeof(UILineRenderer));
            var lineTransform = (RectTransform)lineObject.transform;
            lineTransform.SetParent(_lineRoot, false);
            lineTransform.anchorMin = Vector2.zero;
            lineTransform.anchorMax = Vector2.one;
            lineTransform.offsetMin = Vector2.zero;
            lineTransform.offsetMax = Vector2.zero;
            lineTransform.SetAsFirstSibling();

            var lineRenderer = lineObject.GetComponent<UILineRenderer>();
            lineRenderer.raycastTarget = false;
            lineRenderer.center = false;
            lineRenderer.points = new Vector2[2];
            lineRenderer.lineColor = lineColor;
            lineRenderer.thickness = lineThickness;
            return lineRenderer;
        }

        private void UpdateLinePositions()
        {
            if (_lineRoot == null) return;

            for (var i = 0; i < _connections.Count; i++)
            {
                var connection = _connections[i];
                var lineRenderer = _lineRenderers[i];
                if (!ShouldRenderConnection(connection))
                {
                    lineRenderer.enabled = false;
                    continue;
                }

                lineRenderer.enabled = true;
                lineRenderer.center = false;
                lineRenderer.thickness = lineThickness;
                lineRenderer.lineColor = GetLineColor(connection);
                EnsurePointCount(lineRenderer, 2);
                lineRenderer.points[0] = GetLocalCenter(connection.From.transform as RectTransform);
                lineRenderer.points[1] = GetLocalCenter(connection.To.transform as RectTransform);
                lineRenderer.SetVerticesDirty();
            }
        }

        private bool ShouldRenderConnection(SlotConnection connection)
        {
            if (connection == null || connection.From == null || connection.To == null)
                return false;

            if (connectInactiveSlotsWhenNeeded)
                return true;

            return connection.From.IsActive && connection.To.IsActive;
        }

        private Color GetLineColor(SlotConnection connection)
        {
            if (connection == null || connection.From == null || connection.To == null)
                return lineColor;

            if (!connection.From.IsActive || !connection.To.IsActive)
                return inactiveLineColor;

            return lineColor;
        }

        private static void EnsurePointCount(UILineRenderer lineRenderer, int pointCount)
        {
            if (lineRenderer.points != null && lineRenderer.points.Length == pointCount)
                return;

            lineRenderer.points = new Vector2[pointCount];
        }

        private Vector2 GetLocalCenter(RectTransform target)
        {
            if (target == null) return Vector2.zero;

            var worldCenter = target.TransformPoint(target.rect.center);
            return _lineRoot.InverseTransformPoint(worldCenter);
        }

        private static ulong GetPairKey(CustomNaviSlot from, CustomNaviSlot to)
        {
            var fromId = (uint)from.GetInstanceID();
            var toId = (uint)to.GetInstanceID();
            if (fromId > toId)
            {
                var temp = fromId;
                fromId = toId;
                toId = temp;
            }

            return ((ulong)fromId << 32) | toId;
        }
    }
}

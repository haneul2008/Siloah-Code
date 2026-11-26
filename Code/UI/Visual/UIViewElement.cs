using System;
using System.Collections.Generic;
using System.Linq;
using Cysharp.Threading.Tasks;
using UnityEngine;

namespace Code.UI.Visual
{
    public class UIViewElement : MonoBehaviour
    {
        [SerializeField] private Transform[] styleContainers;
        [SerializeField] private UIViewElement[] childElements;
        private readonly HashSet<string> _styleClasses = new HashSet<string>();
        private readonly Dictionary<string, int> _statePriorities = new Dictionary<string, int>();
        private readonly List<IStyle> _styles = new List<IStyle>();
        private readonly List<IEffect> _effects = new List<IEffect>();

        private void Awake()
        {
            _styles.Clear();
            _effects.Clear();
            if (styleContainers != null)
            {
                for (var i = 0; i < styleContainers.Length; i++)
                {
                    var container = styleContainers[i];
                    if (container == null) continue;
                    var styleComponents = container.GetComponents<IStyle>();
                    for (var j = 0; j < styleComponents.Length; j++)
                    {
                        var styleComponent = styleComponents[j];
                        styleComponent.Initialize(gameObject);
                    }

                    _styles.AddRange(styleComponents);

                    var effectComponents = container.GetComponents<IEffect>();
                    for (var j = 0; j < effectComponents.Length; j++)
                    {
                        var effectComponent = effectComponents[j];
                        effectComponent.Initialize(gameObject);
                    }

                    _effects.AddRange(effectComponents);
                }
            }

            foreach (var state in _statePriorities)
            {
                ApplyState(state.Key, state.Value, true).Forget();
            }
        }
        
        public void AddStateVoid(string state) => AddState(state).Forget();

        public async UniTask AddState(string state, int priority = 1, bool waitForChildren = false)
        {
            if (!_styleClasses.Add(state))
                return;
            _statePriorities[state] = priority;
            await ApplyState(state, priority, waitForChildren);
        }

        private async UniTask ApplyState(string state, int priority, bool waitForChildren)
        {
            var tasks = new List<UniTask>();

            if (childElements != null && childElements.Length > 0)
            {
                if (waitForChildren)
                {
                    for (var i = 0; i < childElements.Length; i++)
                    {
                        var child = childElements[i];
                        if (!child) continue;
                        tasks.Add(child.AddState(state, priority, true));
                    }
                }
                else
                {
                    for (var i = 0; i < childElements.Length; i++)
                    {
                        var child = childElements[i];
                        if (child == null) continue;
                        child.AddState(state, priority).Forget();
                    }
                }
            }

            if (_styles.Count > 0)
            {
                foreach (var style in _styles)
                {
                    if (style == null) continue;
                    // if (waitForChildren)
                    //     await style.AddState(state, priority);
                    // else
                    tasks.Add(style.AddState(state, priority));
                }
            }

            await UniTask.WhenAll(tasks);
        }
        
        public void RemoveStateVoid(string state) => RemoveState(state).Forget();

        public async UniTask RemoveState(string state, bool waitForChildren = false)
        {
            if (!_styleClasses.Remove(state))
                return;
            _statePriorities.Remove(state);

            List<UniTask> tasks = new List<UniTask>();
            if (childElements != null && childElements.Length > 0)
            {
                if (waitForChildren)
                {
                    for (var i = 0; i < childElements.Length; i++)
                    {
                        var child = childElements[i];
                        if (child == null) continue;
                        tasks.Add(child.RemoveState(state, true));
                    }
                }
                else
                {
                    for (var i = 0; i < childElements.Length; i++)
                    {
                        var child = childElements[i];
                        if (child == null) continue;
                        child.RemoveState(state).Forget();
                    }
                }
            }

            if (_styles.Count > 0)
            {
                foreach (var style in _styles)
                {
                    if (style == null) continue;
                    // if (waitForChildren)
                    //     await style.RemoveState(state);
                    // else
                    tasks.Add(style.RemoveState(state));
                }
            }

            await UniTask.WhenAll(tasks);
        }

        public async UniTask EffectState(string state, int priority = 100, bool withChildren = true)
        {
            if (withChildren)
            {
                if (childElements != null && childElements.Length > 0)
                {
                    for (var i = 0; i < childElements.Length; i++)
                    {
                        var child = childElements[i];
                        if (child == null) continue;
                        child.EffectState(state).Forget();
                    }
                }
            }

            if (_styleClasses.Add(state))
            {
                List<UniTask> addTask = new List<UniTask>();

                if (_styles.Count > 0)
                {
                    foreach (var style in _styles)
                    {
                        if (style == null) continue;
                        addTask.Add(style.AddState(state, priority));
                    }
                }

                await UniTask.WhenAll(addTask);
            }

            if (_styleClasses.Remove(state))
            {
                List<UniTask> removeTask = new List<UniTask>();

                if (_styles.Count > 0)
                {
                    foreach (var style in _styles)
                    {
                        if (style == null) continue;
                        // if (waitForChildren)
                        //     await style.RemoveState(state);
                        // else
                        removeTask.Add(style.RemoveState(state));
                    }
                }

                await UniTask.WhenAll(removeTask);
            }
        }

        public async UniTask PlayEffect(string effect, bool playEffectState = false)
        {
            if (playEffectState)
                EffectState(effect, 100, false).Forget();

            var tasks = new List<UniTask>();

            if (childElements != null && childElements.Length > 0)
            {
                for (var i = 0; i < childElements.Length; i++)
                {
                    var child = childElements[i];
                    if (child == null) continue;
                    child.PlayEffect(effect, playEffectState).Forget();
                }
            }

            if (_effects.Count > 0)
            {
                foreach (var ef in _effects)
                {
                    if (ef == null) continue;
                    tasks.Add(ef.PlayEffect(effect));
                }
            }

            await UniTask.WhenAll(tasks);
        }

        public bool HasState(string state)
        {
            return _styleClasses.Contains(state);
        }

        public async UniTask ClearStates(bool waitForChildren = false)
        {
            var styles = _styleClasses.ToList();
            var tasks = Enumerable.Select(styles, style => RemoveState(style, waitForChildren)).ToList();
            await UniTask.WhenAll(tasks);
        }
    }
}

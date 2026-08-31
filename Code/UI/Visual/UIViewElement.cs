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
        private readonly List<IStyle> _styles = new List<IStyle>();

        private void Awake()
        {
            _styles.Clear();
            if (styleContainers == null) return;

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
            }
        }

        public async UniTask AddState(string state, int priority = 1, bool waitForChildren = false)
        {
            if (!_styleClasses.Add(state))
                return;
            List<UniTask> tasks = new List<UniTask>();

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
                        child.AddState(state, priority, false).Forget();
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

        public async UniTask RemoveState(string state, bool waitForChildren = false)
        {
            if (!_styleClasses.Remove(state))
                return;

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

        public async UniTask EffectState(string state, int priority = 100, float delay = 0f)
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
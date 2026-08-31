using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using UnityEngine;
using UnityEngine.Events;

namespace Code.Dialogue
{
    [Serializable]
    public class DialogueCallback
    {
        public string key;
        public UnityEvent callback;
    }
    
    public class DialogueCallbackHolder : MonoBehaviour
    {
        [SerializeField] public DialogueCallback[] callbacks;
        private Dictionary<string, Action> _callbacks;

        private void Awake()
        {
            _callbacks = callbacks.ToDictionary<DialogueCallback, string, Action>(k => k.key, v => v.callback.Invoke);
        }

        public void InvokeMethod(string methodName)
        {
            if(_callbacks.ContainsKey(methodName)) 
            {
                _callbacks[methodName].Invoke();
                return;
            }
            
            var type = GetType();
            var method = type.GetMethod(methodName, BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
            if (method == null) return;

            var callback = Delegate.CreateDelegate(typeof(Action), this, method, false) as Action;
            if (callback == null) return;

            _callbacks.Add(methodName, callback);
            callback.Invoke();
        }
    }
}

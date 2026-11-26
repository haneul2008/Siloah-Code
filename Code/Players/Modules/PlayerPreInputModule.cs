using System;
using System.Collections.Generic;
using System.Linq;
using Code.Modules;
using UnityEngine;

namespace Code.Players.Modules
{
    public struct StateBufferInputData
    {
        public int Id { get; private set; }
        public string StateName { get; private set; }
        public float InputTime { get; private set; }
        public int Priority { get; private set; }

        public StateBufferInputData(string stateName, float inputTime, int priority, int id = 0)
        {
            Id = id;
            StateName = stateName;
            InputTime = inputTime;
            Priority = priority;
        }
    }

    public class PlayerPreInputModule : MonoBehaviour, IModule
    {
        [SerializeField] private float bufferWindow = 0.3f; // 유효 시간
        [SerializeField] private int maxSameStateCount = 3;
        [SerializeField] private float inputMinSpacing = 0.02f;
        
        public string LastChangeStateName { get; private set; }
        public string NextChangeStateName => _inputBuffer.FirstOrDefault().StateName ?? string.Empty; 

        private Player _player;
        private List<StateBufferInputData> _inputBuffer;
        private int _nextInputId;

        public void Initialize(ModuleOwner owner)
        {
            _inputBuffer = new List<StateBufferInputData>();
            _player = owner as Player;

            Debug.Assert(_player != null, $"{owner.name} is not a player");
        }

        public bool CheckNextAction(out string stateName)
        {
            while (_inputBuffer.Count > 0)
            {
                var nextData = _inputBuffer[0];
                _inputBuffer.RemoveAt(0);

                if (Time.time - nextData.InputTime <= bufferWindow)
                {
                    stateName = nextData.StateName;
                    LastChangeStateName = stateName;
                    return true;
                }
            }

            stateName = string.Empty;
            return false;
        }

        public bool TryPeekNextAction(out StateBufferInputData input)
        {
            _inputBuffer.RemoveAll(data => Time.time - data.InputTime > bufferWindow);
            input = _inputBuffer.FirstOrDefault();
            return _inputBuffer.Count > 0;
        }

        public void AddToBuffer(string stateName, int priority, bool canOverlapState = true)
            => TryAddToBuffer(stateName, priority, out _, canOverlapState);

        public bool TryAddToBuffer(string stateName, int priority, out int inputId,
            bool canOverlapState = true)
        {
            inputId = 0;
            _inputBuffer.RemoveAll(data => Time.time - data.InputTime > bufferWindow);
            float currentTime = Time.time;
            int sameStateCount = 0;
            bool alreadyExists = false;
            bool isTooFast = false;

            foreach (var data in _inputBuffer)
            {
                if (data.StateName.Equals(stateName, StringComparison.Ordinal))
                {
                    alreadyExists = true;
                    sameStateCount++;
                }

                if (Mathf.Abs(currentTime - data.InputTime) < inputMinSpacing)
                {
                    isTooFast = true;
                }
            }

            if (!canOverlapState && alreadyExists) return false;
            if (sameStateCount >= maxSameStateCount) return false;
            if (isTooFast) return false;

            inputId = ++_nextInputId;
            var newData = new StateBufferInputData(stateName, currentTime, priority, inputId);

            int insertIndex = _inputBuffer.Count;
            for (int i = 0; i < _inputBuffer.Count; i++)
            {
                if (newData.Priority < _inputBuffer[i].Priority)
                {
                    insertIndex = i;
                    break;
                }
            }
            
            _inputBuffer.Insert(insertIndex, newData);
            return true;
        }

        public void ClearStateBuffer(string stateName)
            => _inputBuffer.RemoveAll(data => data.StateName == stateName);

        public bool IsSameAsNextBuffer(string checkStateName) 
            => NextChangeStateName.Equals(checkStateName, StringComparison.Ordinal);
        
        public bool IsSameAsLastBuffer(string checkStateName) 
            => LastChangeStateName.Equals(checkStateName, StringComparison.Ordinal);

        public bool HasActionBuffer()
        {
            return _inputBuffer.Count > 0;
        }
        
        public void ClearActionBuffer()
        {
            _inputBuffer.Clear();
        }
    }
}

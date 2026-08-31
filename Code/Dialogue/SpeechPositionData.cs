using System;
using UnityEngine;

namespace Code.Dialogue
{
    [Serializable]
    public struct SpeechPositionData
    {
        public Transform Transform;
        public float Height;

        public Vector3 WorldPosition =>
            Transform == null ? Vector3.zero : Transform.position + Vector3.up * Height;
    }
}

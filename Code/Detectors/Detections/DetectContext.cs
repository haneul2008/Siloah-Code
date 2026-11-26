using System;
using Code.Contexts;
using UnityEngine;

namespace Code.Detectors.Detections
{
    public struct DetectContext : IContext, IEquatable<DetectContext>
    {
        public Collider Collider { get; private set; }
        public Vector3 Point { get; private set; }  
        public Vector3 Normal { get; private set; }
    
        public DetectContext(Collider col, Vector3 point, Vector3 normal = default)
        {
            Collider = col;
            Point = point;
            Normal = normal;
        }

        public bool Equals(DetectContext other)
        {
            return Equals(Collider, other.Collider) && Point.Equals(other.Point) && Normal.Equals(other.Normal);
        }

        public override bool Equals(object obj)
        {
            return obj is DetectContext other && Equals(other);
        }

        public override int GetHashCode()
        {
            return HashCode.Combine(Collider, Point, Normal);
        }
    }
}
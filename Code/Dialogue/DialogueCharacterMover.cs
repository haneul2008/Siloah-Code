using System;
using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using UnityEngine;

namespace Code.Dialogue
{
    public class DialogueCharacterMover : MonoBehaviour
    {
        [SerializeField] private List<Vector3> points = new List<Vector3>();
        private int _idx = 0;

        public void MoveToNext()
        {
            Debug.Log($"Move to  {points[_idx]}");
            _idx = (_idx + 1) % points.Count;
            transform.position = points[_idx];
        }

#if UNITY_EDITOR
        private void OnDrawGizmosSelected()
        {
            Gizmos.color = Color.red;
            foreach (var point in points)
            {
                Gizmos.DrawWireSphere(point, 0.5f);
            }

            Gizmos.color = Color.white;
        }
#endif
    }
}
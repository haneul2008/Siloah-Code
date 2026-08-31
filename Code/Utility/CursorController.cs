using System;
using UnityEngine;

namespace Code.Utility
{
    public class CursorController : MonoBehaviour
    {
        private void Start()
        {
#if !UNITY_EDITOR
            Cursor.visible = false;
#endif
        }
    }
}
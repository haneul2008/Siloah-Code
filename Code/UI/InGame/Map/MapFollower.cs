using System;
using UnityEngine;

namespace Code.UI.InGame.Map
{
    public class MapFollower : MonoBehaviour
    {
        [SerializeField] private Transform mapList;

        private void LateUpdate()
        {
            transform.position = mapList.position;
        }
    }
}
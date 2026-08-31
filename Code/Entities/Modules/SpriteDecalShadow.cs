using System;
using UnityEngine;

namespace Code.Entities.Modules
{
    public class SpriteDecalShadow : MonoBehaviour
    {
        [SerializeField] private Transform pointTrm;
        
        [SerializeField] private float widthRatio = 1.2f;
        [SerializeField] float heightRatio = 1.0f;

        [SerializeField] private float maxShadowDistance = 5f;
        [SerializeField] private float minShadowSize = 0.1f;
        [SerializeField] private float castStartYOffset = -1f;
        
        [SerializeField] private LayerMask groundLayer;

        [SerializeField] private float defaultSize = 1.0f;
        private float _currentSize;

        private void Start()
        {
            SetCurrentSize(defaultSize);
            SetDecalSize(defaultSize);
        }

        public void SetCurrentSize(float size) => _currentSize = size;
        
        public void SetDecalSize(float size)
        {
            float width = size * widthRatio;
            float height = size * heightRatio;
            
            pointTrm.localScale = new Vector3(width, height, 1);
        }

        private void LateUpdate()
        {
            Vector3 origin = pointTrm.position;
            origin.y += castStartYOffset;
            Ray ray = new Ray(origin, Vector3.down);
            RaycastHit hit;
            if (Physics.Raycast(ray, out hit, 70, groundLayer))
            {
                float ratio = hit.distance / maxShadowDistance;
                
                float size = Mathf.Lerp(_currentSize, minShadowSize, ratio);
                SetDecalSize(size);
            }
        }

        private void OnValidate()
        {
            if(pointTrm != null)
                SetDecalSize(defaultSize);
        }
    }
}
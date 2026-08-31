using UnityEngine;
using UnityEngine.UI;

namespace Code.UI.InGame.CustomElements
{
    public class RadialLayout : LayoutGroup
    {
        public float distance;
        public float whRatio = 1;
        [Range(0f, 360f)] public float minAngle;
        [Range(0f, 360f)] public float maxAngle;
        [Range(0f, 360f)] public float startAngle;
        
        protected override void OnEnable()
        {
            base.OnEnable();
            CalculateRadial();
        }

        public override void SetLayoutHorizontal()
        {
        }

        public override void SetLayoutVertical()
        {
        }

        public override void CalculateLayoutInputVertical()
        {
            CalculateRadial();
        }

        public override void CalculateLayoutInputHorizontal()
        {
            CalculateRadial();
        }
#if UNITY_EDITOR
        protected override void OnValidate()
        {
            base.OnValidate();
            SetDirty();
        }
#endif
        void CalculateRadial()
        {
            m_Tracker.Clear();
            if (transform.childCount == 0)
                return;
            float fOffsetAngle = transform.childCount > 1
                ? (maxAngle - minAngle) / (transform.childCount - 1)
                : 0f;

            float fAngle = startAngle;
            for (int i = 0; i < transform.childCount; i++)
            {
                RectTransform child = (RectTransform)transform.GetChild(i);
                if (child != null)
                {
                    m_Tracker.Add(this, child,
                        DrivenTransformProperties.Anchors |
                        DrivenTransformProperties.AnchoredPosition |
                        DrivenTransformProperties.Pivot);
                    Vector3 pos = new Vector3(Mathf.Cos(fAngle * Mathf.Deg2Rad) * whRatio, Mathf.Sin(fAngle * Mathf.Deg2Rad), 0);
                    child.localPosition = pos * distance;
                    child.anchorMin = child.anchorMax = child.pivot = new Vector2(0.5f, 0.5f);
                    fAngle += fOffsetAngle;
                }
            }
        }
    }
}

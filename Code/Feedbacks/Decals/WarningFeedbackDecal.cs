using UnityEngine;
using UnityEngine.Rendering.Universal;

namespace Feedbacks.Decals
{
    public class WarningFeedbackDecal : MonoBehaviour
    {
        [SerializeField] private DecalProjector projector;
        [SerializeField] private float sizeCorrection = 0.1f;

        public void SetSize(float radius)
        { 
            float diameter = radius * 2 + sizeCorrection;
            projector.size = new Vector3(diameter, diameter, projector.size.z);
        }

        public void SetActive(bool active)
        {
            projector.gameObject.SetActive(active);
        }
    }
}
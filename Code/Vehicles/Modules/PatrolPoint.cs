using UnityEngine;

namespace Code.Vehicles.Modules
{
    public class PatrolPoint : MonoBehaviour
    {
        public Vector3 Point => transform.position;

        private void OnDrawGizmos()
        {
#if UNITY_EDITOR
            
            Gizmos.color = Color.red;
            Gizmos.DrawSphere(transform.position, 0.1f);
            
#endif
            
        }
    }
}
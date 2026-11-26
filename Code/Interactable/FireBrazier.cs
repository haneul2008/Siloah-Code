using System.Reflection;
using Code.Modules;
using Code.Statuses;
using UnityEngine;

namespace Code.Interactable
{
    public class FireBrazier : MonoBehaviour
    {
        [SerializeField] StatusType requiredStatus;
        
        private bool CheckCanIgnite(ModuleOwner owner)
        {
            var status = owner.GetModule<StatusModule>();
            if (!status) return false;
            
            return status.Has(requiredStatus);
        }
        
        
    }
}

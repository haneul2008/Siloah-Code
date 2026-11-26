using Code.Core;
using Code.Utility.Properties;
using UnityEngine;

namespace Code.Entities.FSM
{
    [CreateAssetMenu(fileName = "StateData", menuName = "SO/FSM/StateData", order = 0)]
    public class StateDataSO : ScriptableObject, IFactory<EntityState>
    {
        public string stateName;
        public string className;
        [SerializeReference, SubclassSelector] private EntityState targetState;
        //hash는 public 으로 안하면 저장이 안되서 런타임에서 에러가 생긴다. 주의!
        public PropertyDataSO animationParam;

        public EntityState GetInstance()
        {
            if (targetState != null) return targetState.Clone() as EntityState;

#if UNITY_EDITOR
            Debug.LogWarning($"{nameof(targetState)} is null");
#endif
            return null;

        }
    }
}
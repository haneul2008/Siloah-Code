using Code.Utility.Properties;
using UnityEngine;

namespace Code.Entities.FSM
{
    [CreateAssetMenu(fileName = "StateData", menuName = "SO/FSM/StateData", order = 0)]
    public class StateDataSO : ScriptableObject
    {
        public string stateName;
        public string className;
        //hash는 public 으로 안하면 저장이 안되서 런타임에서 에러가 생긴다. 주의!
        public int animationHash;
        public PropertyDataSO animationParam;
    }
}
using UnityEngine;

namespace Code.Entities.FSM
{
    [CreateAssetMenu(fileName = "StateDataList", menuName = "SO/FSM/StateList", order = 0)]
    public class StateDataListSO : ScriptableObject
    {
        public StateDataSO[] stateDataList;
    }
}
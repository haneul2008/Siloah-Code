using System.Collections.Generic;
using UnityEngine;

namespace Code.SaveSystem
{
    [CreateAssetMenu(fileName = "GameSaveableListData", menuName = "SO/SaveSystem/List")]
    public class GameSaveableDataListSO : ScriptableObject
    {
        [Tooltip("0번부터 데이터가 로드 된다.")] public List<SaveableBaseSO> dataList;
    }
}
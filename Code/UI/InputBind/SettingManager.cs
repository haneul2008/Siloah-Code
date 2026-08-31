using Code.Core;
using Code.Setting;
using GSheetConv.Runtime;
using UnityEngine;

namespace Code.UI.InputBind
{
    [DefaultExecutionOrder(-1)]
    public class SettingManager : MonoBehaviour
    {
        [SerializeField] private UIInputBindSO  uiInputBindSO;
        [SerializeField] private UserSettingSO userSettingSo;
        [SerializeField] private CSVItemSO itemDescSheet;
        [SerializeField] private KeyIconDataSO keyIconDataSO;

        private void Awake()
        {
            DisplayableSO.SetUserSettingSO(userSettingSo);
            DisplayableSO.SetItemDescSheet(itemDescSheet);
            userSettingSo.Initialize();
            uiInputBindSO.Initialize();
            keyIconDataSO.Initialize();
        }

        private void OnDestroy()
        {
            DisplayableSO.SetUserSettingSO(null);
            DisplayableSO.SetItemDescSheet(null);
            userSettingSo.Dispose();
            uiInputBindSO.Dispose();
            keyIconDataSO.Dispose();
        }
    }
}

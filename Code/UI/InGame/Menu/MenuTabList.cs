using System.Collections.Generic;
using System.Linq;
using Code.UI.UIStateMachine;
using EventSystem;
using UnityEngine;

namespace Code.UI.InGame.Menu
{
    public class MenuTabList : MonoBehaviour
    {
        [SerializeField] private MenuTab[] menuTabs;
        [SerializeField] private GameEventChannelSO uiChannel;

        private Dictionary<UIStateType, MenuTab> _menuTabDict;
        private MenuTab _currentTab;
        
        public List<UIStateType> TabList { get; private set; } 
        
        private void Awake()
        {
            _menuTabDict = menuTabs.ToDictionary(x => x.TabState);
            TabList = menuTabs.Select(x => x.TabState).ToList();
            uiChannel.AddListener<SubUIChangeEvent>(HandleSubUIChange);
            
            _currentTab = menuTabs[0];
            menuTabs[0].SetOpened(true);
        }

        private void OnDestroy()
        {
            uiChannel.RemoveListener<SubUIChangeEvent>(HandleSubUIChange);
        }

        private void HandleSubUIChange(SubUIChangeEvent obj)
        {
            if (!_menuTabDict.TryGetValue(obj.NewStateType, out var newTab)) return;
            _currentTab?.SetOpened(false);
            _currentTab = newTab;
            _currentTab.SetOpened(true);
            Debug.Log($"Show Tab for {obj.NewStateType}");
        }
    }
}
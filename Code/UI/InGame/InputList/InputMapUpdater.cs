using EventSystem;
using Cysharp.Threading.Tasks;
using UnityEngine;
using UnityEngine.Localization;
using UnityEngine.Localization.Settings;
using UnityEngine.UI;

namespace Code.UI.InGame.InputList
{
    [RequireComponent(typeof(InputMapListView))]
    public class InputMapUpdater : MonoBehaviour
    {
        [SerializeField] private GameEventChannelSO uiChannel;
        [SerializeField] private GameEventChannelSO settingChannel;
        private bool _needsLayoutRebuild;

        private InputMapListView _inputMapListView;
        private InputMap _currentInputMap;
        private int _refreshRequestId;

        private void Awake()
        {
            _inputMapListView = GetComponent<InputMapListView>();
            uiChannel.AddListener<SelectedElementChange>(HandleSelectElementChange);
            if (settingChannel != null)
                settingChannel.AddListener<LanguageChangeEvent>(HandleLanguageChange);
            LocalizationSettings.SelectedLocaleChanged += HandleSelectedLocaleChanged;
            _needsLayoutRebuild = true;
        }

        private void OnEnable()
        {
            if (_needsLayoutRebuild)
            {
                Canvas.ForceUpdateCanvases();
                LayoutRebuilder.MarkLayoutForRebuild(_inputMapListView.RectTransform);
                _needsLayoutRebuild = false;
            }
        }

        private void OnDestroy()
        {
            uiChannel.RemoveListener<SelectedElementChange>(HandleSelectElementChange);
            if (settingChannel != null)
                settingChannel.RemoveListener<LanguageChangeEvent>(HandleLanguageChange);
            LocalizationSettings.SelectedLocaleChanged -= HandleSelectedLocaleChanged;
        }

        private void HandleSelectElementChange(SelectedElementChange obj)
        {
            _currentInputMap = obj.SelectedObject != null && obj.SelectedObject.TryGetComponent<InputMap>(out var mappable)
                ? mappable
                : null;

            if (_currentInputMap == null)
            {
                RefreshCurrentInputMap(forceRefresh: true);
                return;
            }

            RefreshCurrentInputMap();
            RefreshCurrentInputMapAfterLocalizationAsync(_currentInputMap, ++_refreshRequestId).Forget();
        }

        private void HandleLanguageChange(LanguageChangeEvent obj)
        {
            if (_currentInputMap == null)
            {
                RefreshCurrentInputMap(forceRefresh: true);
                return;
            }

            RefreshCurrentInputMapAfterLocalizationAsync(_currentInputMap, ++_refreshRequestId).Forget();
        }

        private void HandleSelectedLocaleChanged(Locale locale)
        {
            if (_currentInputMap == null)
                return;

            RefreshCurrentInputMapAfterLocalizationAsync(_currentInputMap, ++_refreshRequestId).Forget();
        }

        private async UniTaskVoid RefreshCurrentInputMapAfterLocalizationAsync(InputMap expectedInputMap, int requestId)
        {
            await LocalizationSettings.InitializationOperation.Task;

            if (this == null || !isActiveAndEnabled || requestId != _refreshRequestId || _currentInputMap != expectedInputMap)
                return;

            RefreshCurrentInputMap(forceRefresh: true);
        }

        private void RefreshCurrentInputMap(bool forceRefresh = false)
        {
            _currentInputMap?.RefreshInfoDict();

            bool changed = _inputMapListView.SetInfos(_currentInputMap);
            if (!changed && !forceRefresh)
                return;

            RebuildLayout();
        }

        private void RebuildLayout()
        {
            if (gameObject.activeInHierarchy)
            {
                Canvas.ForceUpdateCanvases();
                LayoutRebuilder.MarkLayoutForRebuild(_inputMapListView.RectTransform);
                _needsLayoutRebuild = false;
                return;
            }

            _needsLayoutRebuild = true;
        }
    }
}

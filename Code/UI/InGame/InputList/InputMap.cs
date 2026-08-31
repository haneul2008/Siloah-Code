using System;
using System.Collections.Generic;
using Code.UI.InputBind;
using UnityEngine;

namespace Code.UI.InGame.InputList
{
    [Serializable]
    public struct InputInfo
    {
        public UIInputType UiInputType;
        public string Name;
    }

    [Serializable]
    public struct AdditionalInputInfos
    {
        public string key;
        public List<InputInfo> Infos;
    }

    public class InputMap : MonoBehaviour
    {
        [field: SerializeField] public List<InputInfo> Infos { get; private set; }
        [field: SerializeField] public List<AdditionalInputInfos> AdditionalInfos { get; private set; }

        private List<InputInfo> _sourceInfos;
        private List<AdditionalInputInfos> _sourceAdditionalInfos;
        private Dictionary<string, AdditionalInputInfos> _additionalInputInfosMap;
        private Dictionary<UIInputType, string> _defaultInfoDict;
        private Dictionary<UIInputType, string> _infoDict;
        private string _currentKey;

        private void Awake()
        {
            CaptureSourceData();
        }

        public bool InfoDictExist => _infoDict != null || (Infos != null && Infos.Count > 0);

        public Dictionary<UIInputType, string> GetInfoDict()
        {
            if (_infoDict == null)
                InitializeInfoDict();

            return _infoDict;
        }

        public void RefreshInfoDict()
        {
            InitializeInfoDict();
            RebuildCurrentInfoDict();
        }

        private void InitializeInfoDict()
        {
            CaptureSourceData();

            _defaultInfoDict = new Dictionary<UIInputType, string>();
            if (_sourceInfos != null)
            {
                for (int i = 0; i < _sourceInfos.Count; i++)
                {
                    var info = _sourceInfos[i];
                    var localizedInfo = info;
                    localizedInfo.Name = GetLocalizedInfoName(i, info.Name);
                    Infos[i] = localizedInfo;
                    _defaultInfoDict[localizedInfo.UiInputType] = localizedInfo.Name;
                }
            }

            _infoDict = _defaultInfoDict;

            if (_sourceAdditionalInfos != null)
            {
                _additionalInputInfosMap = new Dictionary<string, AdditionalInputInfos>();
                AdditionalInfos = CloneAdditionalInfos(_sourceAdditionalInfos);
                foreach (var info in AdditionalInfos)
                {
                    _additionalInputInfosMap[info.key] = info;
                }
            }

            RebuildCurrentInfoDict();
        }

        private void CaptureSourceData()
        {
            if (_sourceInfos == null)
                _sourceInfos = Infos != null ? new List<InputInfo>(Infos) : new List<InputInfo>();

            if (Infos == null)
                Infos = new List<InputInfo>(_sourceInfos);

            if (_sourceAdditionalInfos == null)
                _sourceAdditionalInfos = CloneAdditionalInfos(AdditionalInfos);

            if (AdditionalInfos == null)
                AdditionalInfos = CloneAdditionalInfos(_sourceAdditionalInfos);
        }

        public void SetKey(string key = "")
        {
            if (_infoDict == null)
                InitializeInfoDict();

            _currentKey = key;
            RebuildCurrentInfoDict();
        }

        private void RebuildCurrentInfoDict()
        {
            _infoDict = _defaultInfoDict != null
                ? new Dictionary<UIInputType, string>(_defaultInfoDict)
                : new Dictionary<UIInputType, string>();

            if (_additionalInputInfosMap != null &&
                !string.IsNullOrEmpty(_currentKey) &&
                _additionalInputInfosMap.TryGetValue(_currentKey, out var additionalInfo))
            {
                foreach (var info in additionalInfo.Infos)
                {
                    _infoDict[info.UiInputType] = info.Name;
                }
            }
        }

        private static List<AdditionalInputInfos> CloneAdditionalInfos(List<AdditionalInputInfos> infos)
        {
            var clonedInfos = new List<AdditionalInputInfos>();
            if (infos == null)
                return clonedInfos;

            foreach (var info in infos)
            {
                clonedInfos.Add(new AdditionalInputInfos
                {
                    key = info.key,
                    Infos = info.Infos != null ? new List<InputInfo>(info.Infos) : new List<InputInfo>()
                });
            }

            return clonedInfos;
        }

        private string GetLocalizedInfoName(int index, string fallbackName)
        {
            // GameObjectLocalizer already writes the locale-specific value into Infos.
            // Re-requesting the string here can trigger redundant table loads during locale switches.
            if (Infos != null && index >= 0 && index < Infos.Count && !string.IsNullOrEmpty(Infos[index].Name))
                return Infos[index].Name;

            return fallbackName;
        }
    }
}

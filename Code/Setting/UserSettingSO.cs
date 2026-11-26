using System.IO;
using Code.SaveSystem;
using EventSystem;
using Cysharp.Threading.Tasks;
using TMPro;
using UnityEngine;
using UnityEngine.Localization.Settings;

namespace Code.Setting
{
    [CreateAssetMenu(fileName = "PlayerSettingSO", menuName = "SO/Setting/PlayerSettingSO")]
    public class UserSettingSO : SaveableBaseSO
    {
        private const string DefaultUserDataFileName = "UserData";

        [SerializeField] private GameEventChannelSO settingChannel;
        [SerializeField] private TMP_FontAsset japaneseFallbackFont;
        public UserData userData;
        public VolumeData volumeData;
        public DisplayData displayData;

        public async UniTask InitializeAsync()
        {
            LoadFile();
            await ApplyLanguageToLocalizationAsync(userData.language);
            settingChannel.RaiseEvent(SettingEvents.OnDeviceChangeEvent.Initializer(userData.deviceType));
            settingChannel.RaiseEvent(SettingEvents.OnLanguageChangeEvent.Initializer(userData.language));
        }

        public override void LoadFile()
        {
            var userDataLoadPath = GetUserDataLoadPath();
            var usedLegacyUserDataPath = IsLegacyUserDataPath(userDataLoadPath);

            userData.Load(userDataLoadPath);
            if (usedLegacyUserDataPath)
            {
                userData.Save(GetUserDataSavePath());
            }

            volumeData.Load(GetPath(volumeData.FileName));
            displayData.Load(GetPath(displayData.FileName));
        }

        public void Dispose()
        {
        }


        public async UniTask SetLanguageAsync(LanguageType language)
        {
            userData.SetLanguage(language);
            userData.Save(GetUserDataSavePath());
            await ApplyLanguageToLocalizationAsync(language);

            settingChannel.RaiseEvent(SettingEvents.OnLanguageChangeEvent.Initializer(userData.language));
        }

        public void SetDeviceType(DeviceType dtype)
        {
            userData.SetDeviceType(dtype);
            userData.Save(GetUserDataSavePath());
            settingChannel.RaiseEvent(SettingEvents.OnDeviceChangeEvent.Initializer(userData.deviceType));
        }

        public void SetVolume(VolumeType volumeType, float volume)
        {
            volumeData.SetVolume(volumeType, volume);
            volumeData.Save(GetPath(volumeData.FileName));
        }

        public void SetDisplay(bool fullscreen, ResolutionType resolutionType)
        {
            displayData.SetFullScreen(fullscreen);
            displayData.SetResolution(resolutionType);
            displayData.Save(GetPath(displayData.FileName));
        }

        [ContextMenu("SaveFile")]
        public override void SaveFile()
        {
            userData.Save(GetUserDataSavePath());
            volumeData.Save(GetPath(volumeData.FileName));
        }

        private string GetUserDataSavePath()
        {
            var fileName = string.IsNullOrWhiteSpace(userData.FileName) ? DefaultUserDataFileName : userData.FileName;
            return GetPath(fileName);
        }

        private string GetUserDataLoadPath()
        {
            var savePath = GetUserDataSavePath();
            if (File.Exists(savePath))
                return savePath;

            var legacyPath = GetPath(userData.FileName);
            if (IsLegacyUserDataPath(legacyPath) && File.Exists(legacyPath))
                return legacyPath;

            return savePath;
        }

        private bool IsLegacyUserDataPath(string path)
        {
            return string.IsNullOrWhiteSpace(userData.FileName) && path == GetPath();
        }

        private async UniTask ApplyLanguageToLocalizationAsync(LanguageType language)
        {
            await LocalizationSettings.InitializationOperation.Task;

            var localeCode = language == LanguageType.cn ? "zh-Hans" : language.ToString();
            var locale = LocalizationSettings.AvailableLocales.GetLocale(localeCode);
            if (locale == null)
            {
                Debug.LogWarning($"[PlayerSettingSo] Language {language} not supported");
                if (LocalizationSettings.AvailableLocales != null)
                {
                    locale = LocalizationSettings.AvailableLocales.GetLocale(LanguageType.ko.ToString())
                          ?? LocalizationSettings.AvailableLocales.GetLocale(LanguageType.en.ToString());
                }
            }

            if (locale == null)
            {
                Debug.LogError("[PlayerSettingSo] No locale is available to assign as SelectedLocale");
                return;
            }

            SetJapaneseFontPriority(locale.Identifier.Code == "ja");
            LocalizationSettings.SelectedLocale = locale;
        }

        private void SetJapaneseFontPriority(bool preferJapanese)
        {
            if (japaneseFallbackFont == null)
                return;

            var fallbacks = TMP_Settings.fallbackFontAssets;
            if (fallbacks == null)
                return;

            var currentIndex = fallbacks.IndexOf(japaneseFallbackFont);
            var targetIndex = preferJapanese ? 0 : fallbacks.Count - 1;
            if (currentIndex < 0 || currentIndex == targetIndex)
                return;

            fallbacks.RemoveAt(currentIndex);
            fallbacks.Insert(targetIndex, japaneseFallbackFont);
        }
        
#if UNITY_EDITOR
        [ContextMenu("UpdateDevice")]
        public void UpdateDevice()
        {
            settingChannel.RaiseEvent(SettingEvents.OnDeviceChangeEvent.Initializer(userData.deviceType));
        }

        [ContextMenu("Reset Jsons")]
        public void ResetJsons()
        {
            //Just destroy directory :D
            if (File.Exists(Path))
                File.Delete(Path);
            else
                Debug.Log($"File {Path} does not exist");
        }
#endif
    }
}

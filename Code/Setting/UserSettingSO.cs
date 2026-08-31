using System.IO;
using Code.SaveSystem;
using EventSystem;
using UnityEngine;
using UnityEngine.Localization.Settings;

namespace Code.Setting
{
    [CreateAssetMenu(fileName = "PlayerSettingSO", menuName = "SO/Setting/PlayerSettingSO")]
    public class UserSettingSO : SaveableBaseSO
    {
        private const string DefaultUserDataFileName = "UserData";

        [SerializeField] private GameEventChannelSO settingChannel;
        public UserData userData;
        public VolumeData volumeData;
        public DisplayData displayData;

        public void Initialize()
        {
            LoadFile();
            ApplyLanguageToLocalization(userData.language);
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


        public void SetLanguage(LanguageType language)
        {
            userData.SetLanguage(language);
            userData.Save(GetUserDataSavePath());
            ApplyLanguageToLocalization(language);

            settingChannel.RaiseEvent(SettingEvents.OnLanguageChangeEvent.Initializer(userData.language));
        }

        public void SetDeviceType(DeviceType dtype)
        {
            userData.SetDeviceType(dtype);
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

        private static void ApplyLanguageToLocalization(LanguageType language)
        {
            LocalizationSettings.InitializationOperation.WaitForCompletion();

            var locale = LocalizationSettings.AvailableLocales.GetLocale(language.ToString());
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

            LocalizationSettings.SelectedLocale = locale;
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

using System;
using Code.SaveSystem;
using UnityEngine;

namespace Code.Setting
{
    public enum LanguageType
    {
        ko = 0,
        en = 1,
        cn = 2,
        ja = 3
    }
    public enum DeviceType
    {
        None=-1,
        Keyboard,
        Xbox,
        PS
    }
    [Serializable]
    public class UserData : SaveData
    {
        public LanguageType language;
        public DeviceType deviceType;

        public void SetLanguage(LanguageType lan) => language = lan;
        public void SetDeviceType(DeviceType dtype) => deviceType = dtype;
    }
}

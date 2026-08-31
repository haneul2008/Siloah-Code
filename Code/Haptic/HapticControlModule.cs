using System.Collections.Generic;
using System.Linq;
using Code.Modules;
using Lofelt.NiceVibrations;
using UnityEngine;

namespace Code.Haptic
{
    public class HapticControlModule : MonoBehaviour, IModule
    {
        [SerializeField] private List<GameObject> hapticList;

        private Dictionary<string, HapticSource> _hapticDict;
        
        public void Initialize(ModuleOwner owner)
        {
            _hapticDict = hapticList.Select(g => g.GetComponent<HapticSource>()).ToDictionary(k =>
            {
                Debug.Log(k.name);
                return k.name;
            }, v => v);
        }
        
        public void PlayHaptic(string hapticName)
        {
            if (_hapticDict.TryGetValue(hapticName, out HapticSource source))
            {
                source.Play();
            }
            else
            {
                Debug.LogWarning($"[{hapticName}] 파티클을 찾을 수 없습니다.");
            }
        }
        
        #if UNITY_EDITOR
        [SerializeField] private int testIndex;
        [ContextMenu("Test")]
        public void Test()
        {
            hapticList[testIndex].GetComponent<HapticSource>().Play();
        }
#endif
    }
}
using System.Collections.Generic;
using System.Linq;
using Code.Modules;
using UnityEngine;

namespace Code.Effects
{
    public class ParticleControlModule : MonoBehaviour, IModule
    {
        [SerializeField] private List<GameObject> particleList;

        private Dictionary<string, IPlayableVFX> _particleDict;
        
        public void Initialize(ModuleOwner owner)
        {
            _particleDict = particleList.Select(g => g.GetComponent<IPlayableVFX>()).ToDictionary(k => k.VFXName, v => v);
        }
        
        public void PlayEffect(string effectName)
        {
            if (_particleDict.TryGetValue(effectName, out IPlayableVFX vfx))
            {
                vfx.PlayVFX(Vector3.zero, Quaternion.identity);
            }
            else
            {
                Debug.LogWarning($"[{effectName}] 파티클을 찾을 수 없습니다.");
            }
        }

        public void StopEffect(string effectName)
        {
            if (_particleDict.TryGetValue(effectName, out IPlayableVFX vfx))
            {
                vfx.StopVFX(); 
            }
        }
    }
}
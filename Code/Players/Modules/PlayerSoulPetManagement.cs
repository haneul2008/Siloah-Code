using Code.Contexts.Summons;
using Code.Modules;
using Code.Souls.Core;
using Code.Souls.FollowPets;
using EventSystem;
using UnityEngine;
using UnityEngine.U2D.Animation;
using DependencyInjection.Runtime;
using DependencyInjection.Runtime.Extensions;

namespace Code.Players.Modules
{
    public class PlayerSoulPetManagement : MonoBehaviour, IModule, IAfterInitModule
    {
        [Inject] private Injector _injector;

        [SerializeField] private GameEventChannelSO skillChannel;
        [SerializeField] private SoulPet soulPetPrefab;
        
        private ModuleOwner _owner;
        private Transform _ownerTrm;
        private SoulPet _mainPet;
        
        public void Initialize(ModuleOwner owner)
        {
            _owner = owner;
            _ownerTrm = owner.transform;
        }
        
        public void AfterInitialize()
        {
            skillChannel.AddListener<PlayerSoulChangeEvent>(HandleSoulChange);
        }

        private void OnDestroy()
        {
            skillChannel.RemoveListener<PlayerSoulChangeEvent>(HandleSoulChange);
        }

        private void HandleSoulChange(PlayerSoulChangeEvent evt)
        {
            SetSoulPet(evt.targetSoul);
        }

        private void SetSoulPet(SoulDataSO data)
        {
            if (_mainPet == null) _mainPet = SpawnPet();
            var library = data.auraData.petSpriteLibraryData;
            
            _mainPet.SetUp(CreateSummonContext(_ownerTrm, data.soulType, library, data.auraData.petOffset));
        }

        private SoulPet SpawnPet() => (SoulPet)_injector.Instantiate(soulPetPrefab);

        private SoulPetSummonContext CreateSummonContext(Transform target, SoulType type, SpriteLibraryAsset libraryData, Vector3 offset)
        {
            var context = new SoulPetSummonContext
            (
                _owner,
                target.position,
                target.eulerAngles,
                offset,
                type,
                libraryData
            );
            
            return context;
        }
    }
}

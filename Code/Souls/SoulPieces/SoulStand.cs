using System;
using System.Linq;
using Code.Collectibles.Inventories;
using DependencyInjection.Runtime;
using UnityEngine;
using UnityEngine.Events;

namespace Code.Souls.SoulPieces
{
    public class SoulStand : MonoBehaviour
    {
        [Inject] private SoulInventory _soulInventory;
        [SerializeField] private SoulPiece targetSoulPiece;
        [SerializeField] private UnityEvent<bool> OnSoulActive;
        
        private void Start()
        {
            SoulActiveCheck();
        }
        
        private void SoulActiveCheck()
        {
            if (targetSoulPiece == null || _soulInventory == null)
                return;

            bool hasSoul = targetSoulPiece.TargetSoulDataList.All(s => _soulInventory.Has(s));
            targetSoulPiece?.gameObject.SetActive(!hasSoul);
            OnSoulActive?.Invoke(!hasSoul);
        }

        private void OnValidate()
        {
            targetSoulPiece = GetComponentInChildren<SoulPiece>();
        }
    }
}
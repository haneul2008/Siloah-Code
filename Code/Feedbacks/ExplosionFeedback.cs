using System;
using Code.Combat.Attacks;
using Code.Contexts.Explosions;
using Code.Modules;
using Code.Summons.Explosions;
using Feedbacks;
using Unity.VisualScripting;
using UnityEngine;

namespace Code.Feedbacks
{
    public class ExplosionFeedback : Feedback
    {
        [SerializeField] private ModuleOwner owner;
        [SerializeField] private GameObject explosionPrefab;
        
        public override void PlayFeedback()
        {
            if(owner is not IAttackSource attackSource || attackSource.GetTopSource() is not ModuleOwner topOwner) return;
            
            Explosion explosion = Instantiate(explosionPrefab).GetComponent<Explosion>();

            ExplosionContext context = new ExplosionContext(topOwner, transform.position, transform.eulerAngles, attackSource.GetTopSource());

            explosion.SetUp(context);
        }

        public override void StopFeedback()
        {
            
        }

        private void OnValidate()
        {
            if(owner != null && owner is IAttackSource == false)
                Debug.LogError($"Owner is not attack source : {owner}");
        }
    }
}
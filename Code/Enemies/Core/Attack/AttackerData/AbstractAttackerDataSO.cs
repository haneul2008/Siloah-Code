using Ami.BroAudio;
using Feedbacks.Contexts;
using GondrLib.ObjectPool.RunTime;
using UnityEngine;

namespace Code.Enemies.Core.Attack.AttackerData
{
    public abstract class AbstractAttackerDataSO : ScriptableObject
    {
        [field:SerializeField] public AttackerType AttackerType { get; private set; }
        
        [Header("Impulse")]
        public ImpulseFeedbackDataSO impulseData;
        public bool isAlwaysUseImpulse;
        
        [Header("Effect")]
        public PoolItemSO effectPoolItem;
        public Vector3 effectPosition;
        
        [Header("Movement")] 
        public Vector3 startAttackForce; //오른쪽을 바라보고 있다는 기준 공격시 움직일량
        public Vector3 successAttackForce; //오른쪽을 바라보고 있다는 기준 공격시 움직일량
        
        [Header("Sound")]
        public SoundID soundId;
    }
}
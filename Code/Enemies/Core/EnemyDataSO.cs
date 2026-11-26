using Code.Combat;
using Code.Enemies.Core.Addon;
using Code.Enemies.Core.Attack.AttackerData;
using Code.Enemies.Core.Colliders.Data;
using Code.Entities.StatSystem;
using Code.Souls.Core;
using GondrLib.ObjectPool.RunTime;
using System.Collections.Generic;
using Unity.Behavior;
using UnityEngine;

namespace Code.Enemies.Core
{
    [CreateAssetMenu(fileName = "EnemyDataSO", menuName = "SO/Enemy/Data/EnemyDataSO", order = 0)]
    public class EnemyDataSO : ScriptableObject
    {   
        [Header("Enemy Info")]
        public string objName;                       // 적 오브젝트 이름
        public string enemyName;                     // 적 이름
        public SoulType enemyType;                   // 적의 진영 (악마, 신, 중립)
        [TextArea(2, 5)] public string description;  // 적 설명
        public bool isUseGravity = true;             // 중력 사용 여부
        public bool isStatic = false;                // 고정 사용 여부
        public bool isDamageWithSoul;
        public PoolItemSO targetItem; //비어있으면 normalEnemy풀 아이템을 뽑음

        [Header("Hit Reaction")]
        [Tooltip("Light: 큰 자세 반응, Standard: 인간형, Elastic: 슬라임, Heavy: 중량형, Unflinching: 일반타 무경직")]
        public EnemyHitReactionGrade hitReactionGrade = EnemyHitReactionGrade.Standard;
        [Tooltip("활성화하면 공격 데이터의 고정 대상 넉백 허용 여부와 관계없이 넉백과 에어본을 무시합니다.")]
        public bool isKnockbackImmune;
        public bool isHitImmune;
        
        [Header("Enemy Class Data")]
        public BehaviorGraph btGraph;                         // 적의 Behaviour 그래프
        public RuntimeAnimatorController controller;          // 적의 에니메이터 컨트롤러
        public EnemySoundDataSO soundData;                    // 적의 사운드 데이터
        public EntityCombatDataSO combatData;                 // 적의 전투관련 데이터 (예:타겟팅을 위한 가로 사이즈)
        public StatOverrideListSO statOverrides;              // 적의 스텟들
        public AbstractColliderDataSO colliderData;           // 적의 콜라이더 데이터
        public List<EnemyAddonSO> enemyAddonList;             // 적의 특징의 따른 효과를 상속 없이 만들기 위한 에드온 시스템
        public List<AbstractAttackerDataSO> attackerDataList;  // 적의 공격 데이터 (번호는 지정해두고 외워서 사용 할 것 같음)
    }
}

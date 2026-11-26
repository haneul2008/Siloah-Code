using System;
using System.Collections.Generic;
using System.Linq;
using Code.Detectors;
using Code.Detectors.Datas;
using Code.Detectors.Detections;
using Code.Entities.StatSystem;
using Code.Modules;
using UnityEngine;
using UnityEngine.Events;

namespace Code.Entities.Modules
{
    public enum DirectionType
    {
        LEFT,
        RIGHT,
        FRONT,
        BACK,
    }
    
    public class EntityMovement : MonoBehaviour, IModule, IAfterInitModule
    {
        [SerializeField] protected float _wallBoundDistance;
        
        [SerializeField] private EntityMovementDataSO movementData;
        [SerializeField] private StatSO speedMultiplierStatData;
        [SerializeField] private StatSO gravityMultiplierStatData;
        
        [SerializeField] private Rigidbody rbCompo;
        [SerializeField] private TargetDetector detector;
        [SerializeField] private DetectorDataSO groundDetectorData;
        [SerializeField] private DetectorDataSO groundHeightDetectorData;
        [SerializeField] private DetectorDataSO leftWallDetectorData, rightWallDetectorData, frontWallDetectorData, backWallDetectorData;
        [SerializeField] private LayerMask whatIsGround;
        [SerializeField] private LayerMask whatIsWall;
        
        private EntityStatCompo _statCompo;
        private EntityAnimator _entityAnimator;

        protected bool _isBounded;
        private bool _wallBoundFeedbackPlayed;
        private bool _isAirborneKnockbackActive;
        
        private float _statMoveSpeedMultiplier;
        private StatSO _gravityMultiplierStat;
        private Vector3 _velocityOffset;
        private float _wallStoppedForceDirection;
        private Dictionary<DirectionType, DetectorDataSO> _wallDetectorPairs;
        
        public float MoveSpeedMultiplier { get; private set; } = 1;
        public float GravityMultiplier => (_gravityMultiplierStat?.Value ?? 1f);
        
        private readonly int _moveSpeedHash = Animator.StringToHash("MOVE_SPEED");
        
        public Entity Entity { get; private set; }
        public bool IsForceStopState { get; private set; }
        public bool CanManualMove { get; set; } = true;
        public bool UseGravity { get; private set; } = true;
        public bool IsAirborneKnockbackActive => _isAirborneKnockbackActive;
        public Vector3 CurrentMoveDirection { get; private set; }
        public bool IsGrounded { get; private set; }
        public bool IsStatic { get; private set; }

        public float VerticalVelocity => rbCompo.linearVelocity.y;

        public UnityEvent OnLandedEvent; 
        public UnityEvent OnJumpEvent; 
        public UnityEvent OnStopBoundEvent;
        public UnityEvent OnWallBoundEvent;
        public event Action<Vector3> OnMoveEvent;
        
        public void Initialize(ModuleOwner owner)
        {
            Entity = owner as Entity;
            _statCompo = owner.GetModule<EntityStatCompo>();
            _entityAnimator = owner.GetModule<EntityAnimator>();
            
            Debug.Assert(Entity != null, "owner is not Entity");
            Debug.Assert(_statCompo != null, "stat component is null");
            Debug.Assert(_entityAnimator != null, "entity animator is null");
            Debug.Assert(rbCompo != null, "rigidbody is null");

            IsForceStopState = false;

            _wallDetectorPairs = new Dictionary<DirectionType, DetectorDataSO>()
            {
                { DirectionType.LEFT, leftWallDetectorData },
                { DirectionType.RIGHT , rightWallDetectorData },
                { DirectionType.FRONT, frontWallDetectorData },
                { DirectionType.BACK, backWallDetectorData }
            };
        }
        
        public void AfterInitialize()
        {
            _statMoveSpeedMultiplier = _statCompo.SubscribeStat(speedMultiplierStatData, HandleSpeedMultiplierChange, 1);
            if (gravityMultiplierStatData != null)
                _gravityMultiplierStat = _statCompo.GetStat(gravityMultiplierStatData);

            InitGroundState();
        }

        private void OnDestroy()
        {
            _statCompo.UnSubscribeStat(speedMultiplierStatData, HandleSpeedMultiplierChange);
        }

        private void HandleSpeedMultiplierChange(StatSO stat, float currentValue, float previousValue)
        {
            _statMoveSpeedMultiplier = currentValue;
            _entityAnimator.SetParam(_moveSpeedHash, currentValue);
        }

        private void FixedUpdate()
        {
            if (IsForceStopState) return;

            CheckGround();
            ApplyGravity();
            MoveUpdate();
            StopForceMovementAtWall();
        }

        protected void CheckGround()
        {
            bool prev = IsGrounded;
            IsGrounded = DetectGround();

            if (IsGrounded && prev != IsGrounded)
                OnLandedEvent?.Invoke();
        }

        protected void InitGroundState() => IsGrounded = DetectGround();

        private bool DetectGround() => detector?.CheckTargetDetected(groundDetectorData, out _) ?? false;

        public bool IsForceCheckGround()
        {
            CheckGround();
            return IsGrounded;
        }

        private void StopForceMovementAtWall()
        {
            if (Mathf.Approximately(_wallStoppedForceDirection, 0f)) return;

            bool isMovingLeft = _wallStoppedForceDirection < 0f;
            DirectionType direction = isMovingLeft ? DirectionType.LEFT : DirectionType.RIGHT;
            if (!TryGetWallDir(direction, out _)) return;

            Vector3 velocity = rbCompo.linearVelocity;
            velocity.x = 0f;
            velocity.z = 0f;
            rbCompo.linearVelocity = velocity;
            _wallStoppedForceDirection = 0f;
        }

        private void ApplyGravity()
        {
            if (UseGravity == false)
            {
                Vector3 velocity = rbCompo.linearVelocity;
                velocity.y = 0f;
                rbCompo.linearVelocity = velocity;
                return;
            }
            
            // 땅에 있다면 Y 속도를 -0.1로 고정
            if (TryBoundEntity())
            {
                // Debug.Log("바운드");
            }
            else if (IsGrounded)
            {
                Vector3 velocity = rbCompo.linearVelocity;
                velocity.y = -0.1f;
                rbCompo.linearVelocity = velocity;
            }
            else
                rbCompo.AddForce(Vector3.down * (movementData.gravity * GravityMultiplier), ForceMode.Acceleration);
        }
        
        private void MoveUpdate()
        {
            Vector3 velocity;

            if (CanManualMove)
            {
                velocity = CurrentMoveDirection * (movementData.moveSpeed * _statMoveSpeedMultiplier * MoveSpeedMultiplier);
                velocity.y = rbCompo.linearVelocity.y;
            }
            else
                velocity = rbCompo.linearVelocity;
                
            velocity += _velocityOffset;
            
            if (IsGrounded)
            {
                velocity = FollowFloor(velocity);
            }
            
            rbCompo.linearVelocity = velocity;
            
            _velocityOffset = Vector3.zero;
        }
        private bool TryBoundEntity()
        {
            if (!_isAirborneKnockbackActive) return false;
            
            if (IsGrounded) // 땅에서 바운드
            {
                // 바닥에 닿았는데 위로 올라가는 중이면 리턴
                if (VerticalVelocity > 0.1f)
                    return true;
            
                // Debug.Log($"이름 : {Entity.gameObject.name} velocity : {VerticalVelocity} isGround : {IsGrounded}");
                
                if (_isBounded == false && VerticalVelocity <= 0f)
                {
                    _isBounded = true;
                
                    Vector3 velocity = new Vector3(
                        movementData.bounceForceX * Mathf.Sign(rbCompo.linearVelocity.x), movementData.bounceForceY);
                    rbCompo.linearVelocity = velocity;
                }
                else
                {
                    StopAirBone();
                }

                return true;
            }
            
            bool isBounded = false;

            if (TryGetWallDir(DirectionType.LEFT, out var dir) || TryGetWallDir(DirectionType.RIGHT, out dir)) // 벽에서 바운드
            {
                // X축 속도를 반전
                Vector3 velocity = rbCompo.linearVelocity;
                velocity.x = Mathf.Abs(velocity.x) * -Mathf.Sign(dir);
                rbCompo.linearVelocity = velocity;

                isBounded = true;
            }
            
            if (TryGetWallDir(DirectionType.FRONT, out dir) || TryGetWallDir(DirectionType.BACK, out dir)) // 벽에서 바운드
            {
                // Z축 속도를 반전
                Vector3 velocity = rbCompo.linearVelocity;
                velocity.z = Mathf.Abs(velocity.z) * -Mathf.Sign(dir);
                rbCompo.linearVelocity = velocity;
                
                isBounded = true;
            }

            if (isBounded && _wallBoundFeedbackPlayed == false)
            {
                _wallBoundFeedbackPlayed = true;
                OnWallBoundEvent?.Invoke();
            }
            // Debug.Log("다 재끼고 땅");
            return isBounded;
        }

        private void StopAirBone()
        {
            ResetAirborneKnockback();

            OnStopBoundEvent?.Invoke();
        }

        private Vector3 FollowFloor(Vector3 moveVelocity)
        {
            const float groundRayLength = 50f;
            
            // 엔티티 중앙 바닥 위치
            // 바닥을 뚫는 경우 방지를 위해 약간 올림
            Vector3 rayOrigin = Entity.transform.position + Vector3.up * 0.3f;
            
            if (Physics.SphereCast(rayOrigin, groundDetectorData.radius, Vector3.down, out RaycastHit hit, groundRayLength, whatIsGround))
            {
                Quaternion slopeRotation = Quaternion.FromToRotation(Vector3.up, hit.normal);
                return slopeRotation * moveVelocity;
            }
        
            // 바닥이 감지되지 않으면 원래 방향 그대로 리턴
            return moveVelocity;
        }
        
        public void SetMoveDirection(Vector2 inputDir)
        {
            CurrentMoveDirection = new Vector3(inputDir.x, 0, inputDir.y);
            OnMoveEvent?.Invoke(CurrentMoveDirection);
        }
        
        public void SetMoveDirection(Vector3 inputDir)
        {
            CurrentMoveDirection = inputDir; 
            OnMoveEvent?.Invoke(CurrentMoveDirection);
        }

        public void Knockback(Vector3 velocity, bool isAirBone, bool canKnockbackStatic = false)
        {
            if (IsStatic && canKnockbackStatic == false) return;

            _wallBoundFeedbackPlayed = false;
            bool isGrounded = IsForceCheckGround();
            bool shouldStartAirborneKnockback = isAirBone || !isGrounded;

            // 이미 진행 중인 에어본 넉백은 일반 넉백으로 해제 불가
            // 종료는 StopAirBone 또는 명시적인 ResetAirborneKnockback에서만 처리
            if (shouldStartAirborneKnockback && _isAirborneKnockbackActive == false)
            {
                _isAirborneKnockbackActive = true;
                _isBounded = false;
            }
            
            SetCanManualMove(false);
            StopMovement();
            
            // 속도 0 되서 바닥처리되는거 방지용 Y축 임시값
            // rbCompo.linearVelocity = Vector3.up;

            if (isGrounded && isAirBone == false) // 땅이면
                velocity.y = 0;
            else if (isAirBone)
                SetWallCollision(false);
                
            
            // AddForce(velocity, ForceMode.VelocityChange);
            rbCompo.linearVelocity = velocity;
        }

        public void StopMovement()
        {
            CurrentMoveDirection = Vector3.zero;
            rbCompo.linearVelocity = Vector3.zero;
        }

        public bool MoveToPosY(float targetY)
        {
            Vector3 nextPosition = rbCompo.position;
            
            nextPosition.y = Mathf.MoveTowards(
                nextPosition.y, targetY,
                MoveSpeedMultiplier * Time.deltaTime);

            rbCompo.MovePosition(nextPosition);

            return Mathf.Approximately(nextPosition.y, targetY);
        }

        public void Jump()
        {
            StopMovement();
            AddForce(Vector3.up * movementData.jumpForce, ForceMode.Impulse);
            OnJumpEvent?.Invoke();
        }
        
        public void JumpTo(Vector3 direction, float jumpPower)
        {
            StopMovement();
            direction.y = movementData.jumpForce + jumpPower;
            AddForce(direction, ForceMode.VelocityChange);
        }

        public void WarpTo(Vector3 targetPos)
        {
            Entity.transform.position = targetPos;
            rbCompo.position = targetPos;
        }
        
        private bool TryGetWallDir(DirectionType dirType, out float dir)
        {
            var contexts = detector.Detect(_wallDetectorPairs[dirType]).ToArray();
            if (contexts.Length > 0)
            {
                if (dirType == DirectionType.LEFT || dirType == DirectionType.RIGHT)
                    dir = contexts.First().Point.x - Entity.transform.position.x;
                else
                    dir = contexts.First().Point.z - Entity.transform.position.z;
                
                float distance = Mathf.Abs(dir);

                if (dir == 0) return false;
                
                // 캐릭터 중앙이 아니라 0.1정도 옆에서 체크하기 때문에 0.1 추가함 
                if (_wallBoundDistance >= distance)
                {
                    return true;
                }
            }

            dir = 0;
            return false;
            // 옆에 벽이 없으면 그냥 리턴
        }

        public bool TryGetGroundY(out float groundY)
        {
            Vector3 origin = Entity.transform.position + Vector3.up * 0.3f;
            if (Physics.Raycast(origin, Vector3.down, out RaycastHit hit, 50f,
                    whatIsGround, QueryTriggerInteraction.Ignore))
            {
                groundY = hit.point.y;
                return true;
            }

            groundY = 0f;
            return false;
        }

        public bool TryGetGroundHeight(out float height)
        {
            height = 0f;
            if (groundHeightDetectorData == null) return false;

            bool isGround = detector.CheckTargetDetected(groundHeightDetectorData, out HashSet<DetectContext> results);

            if(isGround)
                height = Entity.transform.position.y - results.First().Point.y;
            
            return isGround;
        }

        public bool IsMoving() => CanManualMove && CurrentMoveDirection.magnitude > 0.1f;
        public void AddForce(Vector3 force, ForceMode forceMode = ForceMode.Impulse) => rbCompo.AddForce(force, forceMode);
        public void AddForceUntilWall(Vector3 force, ForceMode forceMode = ForceMode.Impulse)
        {
            _wallStoppedForceDirection = Mathf.Approximately(force.x, 0f) ? 0f : Mathf.Sign(force.x);
            rbCompo.AddForce(force, forceMode);
        }
        public void ClearWallStoppedForce() => _wallStoppedForceDirection = 0f;
        public void SetSpeedMultiplier(float speed = 1f) => MoveSpeedMultiplier = speed;
        public void SetVelocityOffset(Vector3 offset) => _velocityOffset = offset;
        public void SetIsStatic(bool isStatic) => IsStatic = isStatic;
        public void SetCanManualMove(bool canManualMove) => CanManualMove = canManualMove;
        public void SetGravityMultiplier(object key, float ratio, bool isOverwrite = false)
        {
            RemoveGravityMuliplier(key);
            ModifyGravityMuliplier(key, ratio, isOverwrite);
        }

        public void ModifyGravityMuliplier(object key, float ratio, bool isOverwrite = false)
        {
            if (_gravityMultiplierStat != null)
                _statCompo.AddPercentModifier(gravityMultiplierStatData, key, ratio, isOverwrite);
        }

        public void RemoveGravityMuliplier(object key)
            => _gravityMultiplierStat?.RemoveModifier(key);

        public void ResetAirborneKnockback()
        {
            _isAirborneKnockbackActive = false;
            _isBounded = false;
            _wallBoundFeedbackPlayed = false;

            SetWallCollision(true);
            SetCanManualMove(true);
            StopMovement();
        }
        public void SetWallCollision(bool canCollide) => rbCompo.excludeLayers = canCollide ? 0 : whatIsWall;
        public void SetIsForceStopState(bool isForce)
        {
            IsForceStopState = isForce;
            rbCompo.isKinematic = isForce;
        }
        public void SetUseGravity(bool useGravity) => UseGravity = useGravity;

        private void OnDrawGizmosSelected()
        {
            if (detector == null) return;
            
            Gizmos.color = Color.blue;
            Gizmos.DrawRay(detector.transform.position + Vector3.left * _wallBoundDistance, Vector3.right * _wallBoundDistance * 2);
            Gizmos.color = Color.white;
        }
    }
}

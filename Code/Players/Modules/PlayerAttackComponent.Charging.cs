using Code.Combat.Attacks;
using Code.Entities.FSM;
using Code.Players.AttackSystem;
using Code.Players.AttackSystem.Input;
using Code.Players.States;
using UnityEngine;
using UnityEngine.Events;

namespace Code.Players.Modules
{
    public partial class PlayerAttackComponent
    {
        public const string ChargePrepareStateName = "CHARGE_ATTACK_PREPARE";
        public const string ChargeAttackStateName = "CHARGE_ATTACK";

        [Header("Charge Attack")]
        [SerializeField, Min(0.01f)] private float chargeDuration = 0.7f;
        public UnityEvent OnChargeReady = new();
        public UnityEvent OnChargeCanceled = new();
        public UnityEvent OnChargeAttackStarted = new();

        public bool HasCurrentCharge => _chargeInput.HasCurrentCharge;
        public bool IsChargeReady => _chargeInput.IsChargeReady;
        private bool CanReceiveAttackInput => isActiveAndEnabled && _inputOwner != null &&
                                              _inputOwner.PlayerInput.IsAttackPressed;

        private readonly ChargeAttackInput _chargeInput = new();
        private PlayerPreInputModule _preInput;
        private int _startingAttackInputId;
        private Player _inputOwner;
        private EntityStateMachine _inputStateMachine;
        private bool _reportedChargeSetupError;

        private void InitializeAttackInput()
        {
            _inputOwner = _owner as Player;
            
            _preInput = _owner.GetModule<PlayerPreInputModule>();
            _inputStateMachine = _owner.GetModule<EntityStateMachine>();
            
            Debug.Assert(_inputOwner != null, $"Owner is not {nameof(Player)}");
            Debug.Assert(_preInput != null, $"{nameof(PlayerPreInputModule)} is not found");
            Debug.Assert(_inputStateMachine != null, $"{nameof(EntityStateMachine)} is not found");
            
            _inputOwner.PlayerInput.OnAttackReleased += HandleAttackReleased;
            _inputOwner.PlayerInput.OnAttackInputCanceled += CancelAttackInput;
            _owner.OnHitEvent.AddListener(CancelAttackInputOnHit);
            _inputStateMachine.OnStateChanged += HandleAttackStateChanged;
            _chargeInput.ChargeReady += HandleChargeReady;
            _chargeInput.ChargeCanceled += HandleChargeCanceled;
        }

        private void Update()
        {
            _chargeInput.Tick(Time.time, chargeDuration);
        }

        public bool BeginNormalAttack()
        {
            if (!CanReceiveAttackInput || !_inputStateMachine.CanStateChangeable) return false;
            ClearBufferedAttacks();
            _startingAttackInputId = 0;
            _chargeInput.Press(0, Time.time, true);
            return true;
        }

        public void BufferNormalAttack(bool allowCharge)
        {
            if (!CanReceiveAttackInput) return;
            
            _chargeInput.Cancel();
            if (_preInput.TryAddToBuffer("ATTACK", 1, out int inputId))
                _chargeInput.Press(inputId, Time.time, allowCharge);
        }

        public void SetBufferedAttackInput(int inputId) => _startingAttackInputId = inputId;

        public void ClearBufferedAttacks()
        {
            _preInput?.ClearStateBuffer("ATTACK");
            _chargeInput.CancelPendingAttack();
        }

        public void NotifyNormalAttackStarted(bool allowCharge)
        {
            _chargeInput.StartAttack(_startingAttackInputId, allowCharge && CurrentActionData != null &&
                CurrentActionData.canChainToCharge, Time.time, chargeDuration);
        }

        public void CancelAttackInput()
        {
            _chargeInput.Cancel();
            ClearBufferedAttacks();
        }
        
        private void CancelAttackInputOnHit(int damage) => CancelAttackInput();
        private void HandleAttackReleased() =>
            _chargeInput.Release(Time.time, chargeDuration);
        private void HandleChargeReady() => OnChargeReady?.Invoke();
        private void HandleChargeCanceled() => OnChargeCanceled?.Invoke();

        private void HandleAttackStateChanged(EntityState next)
        {
            if (next is PlayerAttackState or
                PlayerChargeAttackPrepareState or PlayerChargeAttackState) return;
            
            CancelAttackInput();
        }

        public bool TryEnterChargePrepare()
        {
            if (!HasCurrentCharge || !_inputStateMachine.CanStateChangeable) return false;
            if (!ValidateChargeSetup())
            {
                _chargeInput.Cancel();
                return false;
            }

            _inputOwner.ChangeState(ChargePrepareStateName);
            return true;
        }

        public bool TryReleaseCharge()
        {
            if (!_inputStateMachine.CanStateChangeable ||
                !_chargeInput.TryConsumeCharge()) return false;

            _inputOwner.ChangeState(ChargeAttackStateName);
            return true;
        }

        public bool CanStartChargeAttack()
        {
            return TryGetAttackHandler(ChargeAttackCombo, out var handler) &&
                   handler != null && handler.AttackComboData != null &&
                   handler.AttackComboData.actions != null && handler.AttackComboData.MaxComboCount == 1 &&
                   handler.AttackComboData[0] != null &&
                   handler.AttackComboData[0].attackData is MovementAttackDataSO &&
                   handler.AttackComboData[0].casterData != null;
        }

        private bool ValidateChargeSetup()
        {
            bool valid = _inputStateMachine.IsValidState(ChargePrepareStateName) &&
                         _inputStateMachine.IsValidState(ChargeAttackStateName) && CanStartChargeAttack();
            
            if (!valid && !_reportedChargeSetupError)
            {
                _reportedChargeSetupError = true;
                Debug.LogWarning("Charge attack setup is incomplete: register both charge states and add " +
                    "the charge combo handler with one MovementAttackData action and caster. " +
                    "Normal attacks remain available.", this);
            }
            
            return valid;
        }

        private void OnDisable() => CancelAttackInput();

        protected override void OnDestroy()
        {
            if (_inputOwner != null)
            {
                _inputOwner.PlayerInput.OnAttackReleased -= HandleAttackReleased;
                _inputOwner.PlayerInput.OnAttackInputCanceled -= CancelAttackInput;
                _inputOwner.OnHitEvent.RemoveListener(CancelAttackInputOnHit);
            }
            
            if (_inputStateMachine != null) _inputStateMachine.OnStateChanged -= HandleAttackStateChanged;
            
            _chargeInput.ChargeReady -= HandleChargeReady;
            _chargeInput.ChargeCanceled -= HandleChargeCanceled;
            
            base.OnDestroy();
        }
    }
}

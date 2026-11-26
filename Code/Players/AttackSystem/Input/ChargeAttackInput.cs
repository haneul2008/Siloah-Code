using System;

namespace Code.Players.AttackSystem.Input
{
    public class ChargeAttackInput
    {
        private enum Phase { None, PendingAttack, Charging, Ready, ChargedRelease }

        private Phase _phase;
        private int _inputId;
        private float _pressedAt;

        public event Action ChargeReady;
        public event Action ChargeCanceled;

        public bool HasCurrentCharge => _phase is Phase.Charging or Phase.Ready or
            Phase.ChargedRelease;
        public bool IsChargeReady => _phase is Phase.Ready or Phase.ChargedRelease;

        public void Press(int inputId, float now, bool canCharge)
        {
            Cancel();
            _inputId = inputId;
            _pressedAt = now;
            _phase = canCharge ? Phase.PendingAttack : Phase.None;
        }

        public void StartAttack(int inputId, bool canCharge, float now, float duration)
        {
            if (_phase != Phase.PendingAttack || inputId != _inputId) return;
            if (!canCharge)
            {
                Cancel();
                return;
            }

            _phase = Phase.Charging;
            Tick(now, duration);
        }

        public void Tick(float now, float duration)
        {
            if (_phase != Phase.Charging || now - _pressedAt < duration) return;
            _phase = Phase.Ready;
            ChargeReady?.Invoke();
        }

        public void Release(float now, float duration)
        {
            Tick(now, duration);
            
            if (_phase == Phase.Ready)
                _phase = Phase.ChargedRelease;
            else if (_phase is Phase.PendingAttack or Phase.Charging)
                Cancel();
        }

        public bool TryConsumeCharge()
        {
            if (_phase != Phase.ChargedRelease) return false;
            _phase = Phase.None;
            return true;
        }

        public void CancelPendingAttack()
        {
            if (_phase == Phase.PendingAttack) Cancel();
        }

        public void Cancel()
        {
            if (_phase == Phase.None) return;
            _phase = Phase.None;
            ChargeCanceled?.Invoke();
        }
    }
}

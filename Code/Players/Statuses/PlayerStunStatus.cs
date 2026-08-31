using Code.Modules;
using Code.Statuses;

namespace Code.Players.Statuses
{
    public class PlayerStunStatus : Status
    {
        private Player _player;
        
        public override void Initialize(ModuleOwner owner)
        {
            base.Initialize(owner);
            
            _player = owner as Player;
        }

        public override void Apply(StatusPayLoad payLoad)
        {
            base.Apply(payLoad);
            
            _player.ChangeState("STUN");
        }

        public override void End()
        {
            base.End();
            
            _player.ChangeState("IDLE");
        }
    }
}
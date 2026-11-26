using Code.Contexts.Projectiles;
using Code.Summons.Projectiles;

namespace Code.ETC
{
    public class Bone : Projectile
    {
        protected override void FixedUpdate()
        {
            _rigid.linearVelocity = _dir * projectileData.speed;
        }
    }
}
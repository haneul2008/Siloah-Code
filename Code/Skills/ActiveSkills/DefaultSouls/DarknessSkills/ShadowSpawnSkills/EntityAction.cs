using UnityEngine;
using Code.Contexts;
using Code.Contexts.Combats;
using Code.Detectors.Datas;
using Code.Utility.Properties;

namespace Code.Skills.ActiveSkills.DefaultSouls.DarknessSkills.ShadowSpawnSkills
{
    public readonly struct EntityAction : IContext
    {
        public readonly Vector3 position;
        public readonly Quaternion rotation;
        public readonly float facingDirection;
        public readonly PropertyDataSO animParam;
        public readonly object animValue;
        public readonly bool isAttackStart;
        public readonly bool castDamage;
        public readonly DetectorDataSO damageCasterData;
        public readonly DamageContext damageContext;
        public readonly float recordTime;

        public EntityAction(Vector3 pos, Quaternion rot, float facingDir, PropertyDataSO param, object value,
            bool isAttackStart, bool castDamage, DetectorDataSO casterData, DamageContext dmgContext, float time)
        {
            position = pos;
            rotation = rot;
            facingDirection = facingDir;
            animParam = param;
            animValue = value;
            this.isAttackStart = isAttackStart;
            this.castDamage = castDamage;
            damageCasterData = casterData;
            damageContext = dmgContext;
            recordTime = time;
        }
    }
}
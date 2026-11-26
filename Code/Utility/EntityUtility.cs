using Code.Entities;
using Code.Entities.Modules;
using Code.Entities.StatSystem;
using Code.Modules;
using Code.Souls.Core;
using UnityEngine;

namespace Code.Utility
{
    public static class EntityUtility
    {
        public static Vector3 GetFacingDirection(ModuleOwner owner)
        {
            EntityRenderer renderer = owner?.GetModule<EntityRenderer>();
            Debug.Assert(renderer != null, $"renderer is null : {owner}");
            return renderer.IsFacingRight ? Vector3.right : Vector3.left;
        }

        public static bool HasElement(Entity entity, out SoulType soulType)
        {
            soulType = entity.GetSoulType();
            return soulType is SoulType.GOD or SoulType.DEVIL;
        }
    }
}
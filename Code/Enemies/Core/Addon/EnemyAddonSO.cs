using System;
using UnityEngine;

namespace Code.Enemies.Core.Addon
{
    public abstract class EnemyAddonSO : ScriptableObject, ICloneable
    {
        protected Enemy _owner;

        public virtual void ActiveAddon(Enemy owner)
        {
            _owner = owner;
        }

        public abstract void UpdateAddon();

        public abstract void Deactivate();


        public object Clone()
        {
            return Instantiate(this);
        }
    }
}
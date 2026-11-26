using System;

namespace Code.UI.InGame
{
    public interface IActivable
    {
        public Action<bool> Activated { get; set; }
    }
}
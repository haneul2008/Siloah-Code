using System;

namespace Code.UI.InGame
{
    public interface IFocusable
    {
        public Action Focused { get; set; }
    }
}
using System;

namespace Code.Collectibles.CollectableItems
{
    [Flags]
    public enum CollectItemType
    {
        None = 0,
        AddMana = 1,
        FireEnergy = 2,
        Everything = AddMana | FireEnergy
    }
}

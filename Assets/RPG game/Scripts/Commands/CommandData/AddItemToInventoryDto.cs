using System;
using TGL.RPG.IdentityRegistry;
using TGL.RPG.Items.InventorySystem.Data;

namespace TGL.RPG.CommandPattern.Samples
{
    /// <summary>
    /// example data object
    /// </summary>
    public record AddItemToInventoryDto<SO_ENUM, INV_ENUM> : InventoryCommandDataBase<SO_ENUM, INV_ENUM> where INV_ENUM: Enum  where SO_ENUM: Enum
    {
        public SoPickableObjectInventoryDB<SO_ENUM, INV_ENUM> PickableObjectInfo { get; set; } // the object that is being added
        public int ItemCount { get; set; }
    }
}
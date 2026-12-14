using TGL.RPG.IdentityRegistry;
using TGL.RPG.Items.InventorySystem.Data;
using TGL.RPG.Items.InventorySystem.Samples;

namespace TGL.RPG.CommandPattern.Samples
{
    /// <summary>
    /// base class for inventory command data, any data related to inventory commands should inherit from this
    /// </summary>
    public abstract record InventoryCommandDataBase<SO_ENUM, INV_ENUM>
    {
	    public SO_ENUM sObjectType;
	    public INV_ENUM InventorySpecificType;
    }
}
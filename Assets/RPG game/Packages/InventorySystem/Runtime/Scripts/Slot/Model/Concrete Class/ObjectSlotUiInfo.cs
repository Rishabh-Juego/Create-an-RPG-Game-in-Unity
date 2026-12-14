using System;
using TGL.RPG.IdentityRegistry;
using TGL.RPG.Items.InventorySystem.Data;
using TGL.RPG.Items.InventorySystem.Samples;
using UnityEngine;

namespace TGL.RPG.Items.InventorySystem
{
    [Serializable]
    public class ObjectSlotUiInfo : InventorySlotInfoUI<ScriptableObjectCategory, InventoryType>
    {
	    public override ScriptableObjectCategory ScriptableObjectType => ScriptableObjectCategory.Inventory;
	    
	    public static IInventorySlotInfo<ScriptableObjectCategory, InventoryType> GetNewObject()
	    {
		    return new ObjectSlotUiInfo();
	    }
	    private ObjectSlotUiInfo()
        {
	        inventorySpecificType = InventoryType.Objects;
        }
    }
}
using System;
using TGL.RPG.IdentityRegistry;
using TGL.RPG.Items.InventorySystem.Data;
using TGL.RPG.Items.InventorySystem.Samples;
using UnityEngine;

namespace TGL.RPG.Items.InventorySystem
{
    [Serializable]
    public class SpellSlotUiInfo : InventorySlotInfoUI<ScriptableObjectCategory, InventoryType>
    {
	    public override ScriptableObjectCategory ScriptableObjectType => ScriptableObjectCategory.Inventory;
	    
	    public static IInventorySlotInfo<ScriptableObjectCategory, InventoryType> GetNewObject()
	    {
		    return new SpellSlotUiInfo();
	    }
	    
	    private SpellSlotUiInfo()
        {
	        inventorySpecificType = InventoryType.Spells;
        }
    }
}
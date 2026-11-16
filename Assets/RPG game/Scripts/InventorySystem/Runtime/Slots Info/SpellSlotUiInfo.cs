using System;
using TGL.RPG.IdentityRegistry;
using TGL.RPG.Items.InventorySystem.Data;
using TGL.RPG.Items.InventorySystem.Samples;
using UnityEngine;

namespace TGL.RPG.Items.InventorySystem
{
    [Serializable]
    public class SpellSlotUiInfo : InventorySlotUiInfo
    {
	    public static IInventorySlotInfo GetNewObject()
	    {
		    return new SpellSlotUiInfo();
	    }
	    
	    private SpellSlotUiInfo()
        {
	        inventorySpecificType = InventoryType.Spells;
        }
    }
}
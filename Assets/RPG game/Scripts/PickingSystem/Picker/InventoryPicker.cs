using TGL.RPG.CommandPattern;
using TGL.RPG.CommandPattern.Samples;
using TGL.RPG.IdentityRegistry;
using TGL.RPG.Items.InventorySystem.Data;
using TGL.RPG.Items.InventorySystem.Samples;
using UnityEngine;

namespace TGL.RPG.Items.PickingSystem
{
	public class InventoryPicker : ItemPicker<ScriptableObjectCategory, InventoryType>
	{
		protected override bool PickItem(IPickable<ScriptableObjectCategory> item)
		{
			if(item.GetObjectData() is not SoPickableObjectInventoryDB<ScriptableObjectCategory, InventoryType> inventoryData)
			{
				Debug.LogError($"Cannot pick item as it is not of {nameof(SoPickableObjectInventoryDB<ScriptableObjectCategory, InventoryType>)} type.", item.GetObject());
				return false;
			}
            
			InventoryResult addResult = AddInventoryItemToInventoryCmd.Generate(inventoryData, item.GetObjectCount());
			if (addResult.IsSuccess) // item is added to inventory
			{
			    item.PickUp(this); // let the item be destroyed
			    pickableItems.Remove(item);
			}
			else
			{
			    Debug.LogWarning($"Failed to pick item {item.GetItemName()} to inventory.", item.GetObject());
			}
			return true;
		}
	}
}
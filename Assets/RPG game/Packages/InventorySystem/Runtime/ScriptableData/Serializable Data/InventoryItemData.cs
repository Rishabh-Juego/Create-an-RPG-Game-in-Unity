using System;
using TGL.RPG.IdentityRegistry;
using TGL.RPG.Items.InventorySystem.Samples;

namespace TGL.RPG.Items.InventorySystem.Data
{
	public class InventoryItemData<T, U> where T: Enum where U : Enum
	{
		public T itemType;
		public string itemId;
		public string displayName;
		public U inventoryType;
	}
}
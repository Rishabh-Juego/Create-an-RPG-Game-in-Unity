using System;
using TGL.RPG.IdentityRegistry;
using TGL.RPG.Items.InventorySystem.Samples;

namespace TGL.RPG.Items.InventorySystem.Data
{
	[Serializable]
	public class InventoryItemData<SO_ENUM, INV_ENUM> where SO_ENUM: Enum where INV_ENUM : Enum
	{
		public SO_ENUM itemType;
		public string itemId;
		public string displayName;
		public INV_ENUM inventoryType;
	}
}
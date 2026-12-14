using System;

namespace TGL.RPG.Items.InventorySystem.Data
{
	public interface IPickabelObjectDB<SO_ENUM, INV_ENUM> where SO_ENUM : Enum where INV_ENUM : Enum
	{
		bool IsItemId(string itemId);
		PickableItemData<SO_ENUM, INV_ENUM> ToData();
		IPickabelObjectDB<SO_ENUM, INV_ENUM> GetItem();
	}
}
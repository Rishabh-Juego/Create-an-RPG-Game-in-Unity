using TGL.RPG.IdentityRegistry;
using TGL.RPG.Items.InventorySystem;
using TGL.RPG.Items.InventorySystem.Data;
using TGL.RPG.Items.InventorySystem.Samples;
using TGL.ServiceLocator;
using UnityEngine;

namespace TGL.RPG.CommandPattern.Samples
{
	public class AddInventoryItemToInventoryCmd : ICommand<AddItemToInventoryDto<ScriptableObjectCategory, InventoryType>>
	{
		public AddItemToInventoryDto<ScriptableObjectCategory, InventoryType> Data { get; protected set; }
		protected InventoryResult _result;
	    
		public static InventoryResult Generate(SoPickableObjectInventoryDB<ScriptableObjectCategory, InventoryType> pickableObjectInfoSo, int addCount)
		{
			AddInventoryItemToInventoryCmd command = new AddInventoryItemToInventoryCmd(pickableObjectInfoSo, addCount);
			return command.Execute() as InventoryResult;
		}
	    
		protected AddInventoryItemToInventoryCmd(SoPickableObjectInventoryDB<ScriptableObjectCategory, InventoryType> pickableObjectInfoSo, int addCount)
		{
			Data = new AddItemToInventoryDto<ScriptableObjectCategory, InventoryType>
			{
				InventorySpecificType = pickableObjectInfoSo.InventoryCategory,
				PickableObjectInfo = pickableObjectInfoSo,
				ItemCount = addCount
			};
		}
	    
		public CommandResult Execute()
		{
			bool itemPickedUp = false;
			string returnMsg = string.Empty;
            
			switch (Data.InventorySpecificType)
			{
				case InventoryType.Objects:
					if (SLocator.GetSlGlobal.TryGet(out IInventoryService playerItemInventoryService))
					{
						if (Data.PickableObjectInfo is SoInventoryObjectItem itemData)
						{
							if (playerItemInventoryService.TryAddItems(itemData, Data.ItemCount))
							{
								itemPickedUp = true;
							}
						}
					}
					else
					{
						Debug.LogWarning($"No inventory service found for items when picking up {Data.PickableObjectInfo._displayName} of type {Data.InventorySpecificType}.", Data.PickableObjectInfo._objectPrefab);
					}
					break;
				case InventoryType.Magic:
					if (SLocator.GetSlGlobal.TryGet(out IInventoryService playerMagicInventoryService))
					{
						if (Data.PickableObjectInfo is SoInventoryMagicItem magicData)
						{
							if (playerMagicInventoryService.TryAddItems(magicData, Data.ItemCount))
							{
								itemPickedUp = true;
							}
						}
					}
					else
					{
						Debug.LogWarning($"No inventory service found for items when picking up {Data.PickableObjectInfo._displayName} of type {Data.InventorySpecificType}.", Data.PickableObjectInfo._objectPrefab);
					}
					break;
				case InventoryType.Spells:
					if (SLocator.GetSlGlobal.TryGet(out IInventoryService playerSpellInventoryService))
					{
						if (Data.PickableObjectInfo is SoInventorySpellItem spellData)
						{
							if (playerSpellInventoryService.TryAddItems(spellData, Data.ItemCount))
							{
								itemPickedUp = true;
							}
						}
					}
					else
					{
						Debug.LogWarning($"No inventory service found for items when picking up {Data.PickableObjectInfo._displayName} of type {Data.InventorySpecificType}.", Data.PickableObjectInfo._objectPrefab);
					}
					break;
			}
			_result = new InventoryResult(itemPickedUp, returnMsg);
			return _result;
		}
        

		public bool Undo()
		{
			throw new System.NotImplementedException();
		}
	}
}
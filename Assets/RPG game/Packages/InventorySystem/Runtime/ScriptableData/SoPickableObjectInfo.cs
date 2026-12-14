using System;
using TGL.RPG.IdentityRegistry;
using TGL.RPG.Items.InventorySystem.Samples;
using TGL.RPG.Items.PickingSystem;
using TGL.RPG.Items.PickingSystem.Samples;
using TGL.RPG.Utilities.Attributes;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Serialization;

namespace TGL.RPG.Items.InventorySystem.Data
{
    /// <summary>
    /// Main base ScriptableObject class for all inventory data.
    /// </summary>
    public abstract class So_InventoryItem<SO_ENUM, INV_ENUM> : SOUniqueScriptable<SO_ENUM>, ISOInventoryItem<SO_ENUM, INV_ENUM> where INV_ENUM: Enum  where SO_ENUM: Enum
    {
        [Space(10), Header("Inventory Data"), Space(5)] public string DisplayName;
        [FormerlySerializedAs("itemIcon")] public Sprite objectIcon;
        [FormerlySerializedAs("itemPrefab")] public PickableItem<SO_ENUM, INV_ENUM> objectPrefab;
        [FormerlySerializedAs("maxStackCount")] public int maxItemStackCount = 1;
        [SerializeField] protected INV_ENUM inventorySpecificType; 
        public bool Stackable => maxItemStackCount > 1;

        public virtual INV_ENUM InventorySpecificType => inventorySpecificType;

        protected void OnValidate()
        {
	        if (ItemRegistry<SO_ENUM>.CheckIsDuplicate(this))
	        {
		        Debug.LogError($"Rename the ID of this object", this);
		        return;
	        }
            // if (sObjectType != ScriptableObjectCategory.Inventory)
            // {
            //     Debug.Log($"Any ScriptableObject that inherits from {typeof(T).Name} must have its {nameof(ScriptableObjectType)} set to {nameof(ScriptableObjectCategory.Inventory)}. fix the issue on {name}.", this);
            //     sObjectType = ScriptableObjectCategory.Inventory;
            // }
        }

        public override string ToString()
        {
	        return $"'{UniqueID}':({DisplayName})";
        }
        
        public InventoryItemData<SO_ENUM, INV_ENUM> ToData()
        {
	        return new InventoryItemData<SO_ENUM, INV_ENUM>()
	        {
		        itemId = UniqueID,
		        displayName = DisplayName,
		        itemType = ScriptableObjectType(),
		        inventoryType = InventorySpecificType
	        };
        }

        public static So_InventoryItem<SO_ENUM, INV_ENUM> GetItem(string otherItemId)
        {
	        SOUniqueScriptable<SO_ENUM> uniqueSo = ItemRegistry<SO_ENUM>.GetUniqueScriptableById(otherItemId);
	        if (uniqueSo != null && uniqueSo is So_InventoryItem<SO_ENUM, INV_ENUM> dataItem)
	        {
		        return dataItem;
	        }
	        return null;
        }

        public bool HasItemId(string itemId)
        {
	        return string.Equals(UniqueID, itemId);
        }

        public ISOInventoryItem<SO_ENUM, INV_ENUM> GetItem()
        {
	        return this;
        }
    }
}
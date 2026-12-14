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
    public abstract class So_InventoryItem<SO_Enum, Inv_Enum> : SOUniqueScriptable<SO_Enum> where Inv_Enum: Enum  where SO_Enum: Enum
    {
        [Space(10), Header("Inventory Data"), Space(5)] public string DisplayName;
        [FormerlySerializedAs("itemIcon")] public Sprite objectIcon;
        [FormerlySerializedAs("itemPrefab")] public PickableItem<SO_Enum> objectPrefab;
        [FormerlySerializedAs("maxStackCount")] public int maxItemStackCount = 1;
        [SerializeField] protected Inv_Enum inventorySpecificType; 
        public bool Stackable => maxItemStackCount > 1;

        public virtual Inv_Enum InventorySpecificType => inventorySpecificType;

        protected void OnValidate()
        {
	        if (ItemRegistry<SO_Enum>.CheckIsDuplicate(this))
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
        
        public InventoryItemData<SO_Enum, Inv_Enum> ToData()
        {
	        return new InventoryItemData<SO_Enum, Inv_Enum>()
	        {
		        itemId = UniqueID,
		        displayName = DisplayName,
		        itemType = ScriptableObjectType(),
		        inventoryType = InventorySpecificType
	        };
        }
        
        public static So_InventoryItem<SO_Enum, Inv_Enum> GetItem(string otherItemId)
        {
	        SOUniqueScriptable<SO_Enum> uniqueSo = ItemRegistry<SO_Enum>.GetUniqueScriptableById(otherItemId);
	        if (uniqueSo != null && uniqueSo is So_InventoryItem<SO_Enum, Inv_Enum> dataItem)
	        {
		        return dataItem;
	        }
	        return null;
        }
    }
}
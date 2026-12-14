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
    public abstract class So_InventoryItem : So_UniqueScriptable
    {
        [Space(10), Header("Inventory Data"), Space(5)] public string DisplayName;
        [FormerlySerializedAs("itemIcon")] public Sprite objectIcon;
        [FormerlySerializedAs("itemPrefab")] public PickableItem objectPrefab;
        [FormerlySerializedAs("maxStackCount")] public int maxItemStackCount = 1;
        [SerializeField] protected InventoryType inventorySpecificType = InventoryType.Undefined; 
        public bool Stackable => maxItemStackCount > 1;
        
        public override ScriptableObjectCategory ObjectType => ScriptableObjectCategory.Inventory;
        public virtual InventoryType InventorySpecificType => inventorySpecificType;

        private void OnValidate()
        {
	        if (ItemRegistry.CheckIsDuplicate(this))
	        {
		        Debug.LogError($"Rename the ID of this object", this);
		        return;
	        }
            if (sObjectType != ScriptableObjectCategory.Inventory)
            {
                Debug.Log($"Any ScriptableObject that inherits from {nameof(So_InventoryItem)} must have its {nameof(ObjectType)} set to {nameof(ScriptableObjectCategory.Inventory)}. fix the issue on {name}.", this);
                sObjectType = ScriptableObjectCategory.Inventory;
            }
        }

        public override string ToString()
        {
	        return $"'{UniqueID}':({DisplayName})";
        }
        
        public InventoryItemData ToData()
        {
	        return new InventoryItemData()
	        {
		        itemId = UniqueID,
		        displayName = DisplayName,
		        itemType = ObjectType,
		        inventoryType = InventorySpecificType
	        };
        }
    }
}
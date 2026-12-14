using System;
using TGL.RPG.IdentityRegistry;
using TGL.RPG.Items.InventorySystem.Samples;
using UnityEngine;

namespace TGL.RPG.Items.InventorySystem.Data
{
    /// <summary>
    /// Main base class for all inventory items data.
    /// </summary>
    [CreateAssetMenu(fileName = nameof(SoInventoryObjectItem), menuName = "Scriptable Objects/Inventory/" + nameof(SoInventoryObjectItem))]
    public class SoInventoryObjectItem : So_InventoryItem<ScriptableObjectCategory, InventoryType>
    {
        public override InventoryType InventorySpecificType => InventoryType.Objects;

        public override ScriptableObjectCategory ScriptableObjectType()
        {
	        return ScriptableObjectCategory.Inventory;
        }
        
        // inventoryType
        private void OnValidate()
        {
	        if (ItemRegistry<ScriptableObjectCategory>.CheckIsDuplicate(this))
	        {
		        Debug.LogError($"Rename the ID of this object", this);
		        return;
	        }
            if (sObjectType != ScriptableObjectCategory.Inventory)
            {
                Debug.Log($"Any ScriptableObject that inherits from {nameof(So_InventoryItem<ScriptableObjectCategory, InventoryType>)} must have its {nameof(ScriptableObjectType)} set to {nameof(ScriptableObjectCategory.Inventory)}. fix the issue on {name}.", this);
                sObjectType = ScriptableObjectCategory.Inventory;
            }

            if (inventorySpecificType != InventoryType.Objects)
            {
                Debug.Log($"Any ScriptableObject that inherits from {nameof(SoInventoryObjectItem)} must have its {nameof(InventoryType)} set to {nameof(InventoryType.Objects)}. fix the issue on {name}.", this);
                inventorySpecificType = InventoryType.Objects;
            }
        }
    }
}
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
    public class SoInventoryObjectItem : SoPickableObjectInventoryDB<ScriptableObjectCategory, InventoryType>
    {
        public override InventoryType InventoryCategory => InventoryType.Objects;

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
                Debug.Log($"Any ScriptableObject that inherits from {nameof(SoPickableObjectInventoryDB<ScriptableObjectCategory, InventoryType>)} must have its {nameof(ScriptableObjectType)} set to {nameof(ScriptableObjectCategory.Inventory)}. fix the issue on {name}.", this);
                sObjectType = ScriptableObjectCategory.Inventory;
            }

            if (inventoryCategory != InventoryType.Objects)
            {
                Debug.Log($"Any ScriptableObject that inherits from {nameof(SoInventoryObjectItem)} must have its {nameof(InventoryType)} set to {nameof(InventoryType.Objects)}. fix the issue on {name}.", this);
                inventoryCategory = InventoryType.Objects;
            }
        }
    }
}
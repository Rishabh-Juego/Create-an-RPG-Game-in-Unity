using System;
using TGL.RPG.IdentityRegistry;
using TGL.RPG.Items.InventorySystem.Samples;
using UnityEngine;

namespace TGL.RPG.Items.InventorySystem.Data
{
    /// <summary>
    /// Main base class for all inventory magic data.
    /// </summary>
    [CreateAssetMenu(fileName = nameof(SoInventorySpellItem), menuName = "Scriptable Objects/Inventory/" + nameof(SoInventorySpellItem))]
    public class SoInventorySpellItem : SoPickableObjectInventoryDB<ScriptableObjectCategory, InventoryType>
    {
        public override InventoryType InventoryCategory => InventoryType.Spells;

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

            if (inventoryCategory != InventoryType.Spells)
            {
                Debug.Log($"Any ScriptableObject that inherits from {nameof(SoInventorySpellItem)} must have its {nameof(InventoryType)} set to {nameof(InventoryType.Spells)}. fix the issue on {name}.", this);
                inventoryCategory = InventoryType.Spells;
            }
        }
    }
}
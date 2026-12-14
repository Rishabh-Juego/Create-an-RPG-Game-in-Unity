using System;
using TGL.RPG.IdentityRegistry;
using TGL.RPG.Items.PickingSystem.Samples;
using UnityEngine;
using UnityEngine.Serialization;

namespace TGL.RPG.Items.InventorySystem.Data
{
    /// <summary>
    /// Main base ScriptableObject class for all inventory storable pickable Objects.
    /// </summary>
    public abstract class SoPickableObjectInventoryData<SO_ENUM, INV_ENUM> : SOUniqueScriptable<SO_ENUM>, IPickabelObjectData<SO_ENUM, INV_ENUM> where INV_ENUM: Enum  where SO_ENUM: Enum
    {
	    #region InspectorVariables
        [FormerlySerializedAs("DisplayName")] [Space(10), Header("Inventory Data"), Space(5)] protected string _displayName;
        [FormerlySerializedAs("objectIcon")] [FormerlySerializedAs("itemIcon")] protected Sprite _objectIcon;
        [FormerlySerializedAs("objectPrefab")] [FormerlySerializedAs("itemPrefab")] protected PickableItem<SO_ENUM, INV_ENUM> _objectPrefab;
        [FormerlySerializedAs("maxItemStackCount")] [FormerlySerializedAs("maxStackCount")] protected int _maxItemStackCount = 1;
        [FormerlySerializedAs("inventorySpecificType")] [SerializeField] protected INV_ENUM inventoryCategory; 
        #endregion InspectorVariables

        #region Properties
        public bool Stackable => _maxItemStackCount > 1;
        
        public virtual string DisplayName => _displayName;
        public virtual Sprite ObjectIcon => _objectIcon;
        public virtual PickableItem<SO_ENUM, INV_ENUM> ObjectPrefab => _objectPrefab;
        public virtual int MaxItemStackCount => _maxItemStackCount;
        public virtual INV_ENUM InventoryCategory => inventoryCategory;
        #endregion Properties

        #region InterfaceMethods
        public PickableItemData<SO_ENUM, INV_ENUM> ToData()
        {
	        return new PickableItemData<SO_ENUM, INV_ENUM>()
	        {
		        itemId = UniqueID,
		        displayName = _displayName,
		        itemType = ScriptableObjectType(),
		        inventoryType = InventoryCategory
	        };
        }

        public bool HasItemId(string itemId)
        {
	        return string.Equals(UniqueID, itemId);
        }

        public IPickabelObjectData<SO_ENUM, INV_ENUM> GetItem()
        {
	        return this;
        }
        #endregion InterfaceMethods

        [ContextMenu("Validate")]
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
	        return $"'{UniqueID}':({_displayName})";
        }

        // public static SoPickableObjectInventoryData<SO_ENUM, INV_ENUM> GetItem(string otherItemId)
        // {
        //  SOUniqueScriptable<SO_ENUM> uniqueSo = ItemRegistry<SO_ENUM>.GetUniqueScriptableById(otherItemId);
        //  if (uniqueSo != null && uniqueSo is SoPickableObjectInventoryData<SO_ENUM, INV_ENUM> dataItem)
        //  {
        //   return dataItem;
        //  }
        //  return null;
        // }
    }
}

using System;
using TGL.RPG.IdentityRegistry;
using TGL.RPG.Items.InventorySystem.Data;
using TGL.RPG.Items.InventorySystem.Samples;
using UnityEngine;

namespace TGL.RPG.Items.InventorySystem
{
    [Serializable]
    public abstract class InventorySlotUiInfo<SO_ENUM, INV_ENUM> : 
	    IInventorySlotInfo<SO_ENUM, INV_ENUM> 
	    where INV_ENUM : Enum  
	    where SO_ENUM : Enum
    {
        // variables
        protected INV_ENUM inventorySpecificType;
        protected string displayName;
        protected int maxSlotStackSize;
        protected int itemCount;
        protected int slotIndex;
        protected SoPickableObjectInventoryData<SO_ENUM, INV_ENUM> _defaultScriptableItem;
        protected SoPickableObjectInventoryData<SO_ENUM, INV_ENUM> _currentScriptableItem;

        // properties
        public string ItemId => _currentScriptableItem?.UniqueID ?? string.Empty;
        // public INV_ENUM InventorySpecificType => inventorySpecificType;
        public INV_ENUM InventoryCategory => inventorySpecificType;
        public string DisplayName => displayName;
        public bool IsStackable => _currentScriptableItem.Stackable;
        public int MaxSlotStackCount => maxSlotStackSize;
        public bool IsFull => itemCount == maxSlotStackSize;
        public int CurrentStackCount => itemCount;
        public int SlotIndex => slotIndex;
        public SoPickableObjectInventoryData<SO_ENUM, INV_ENUM> EmptyItemSo => _defaultScriptableItem;
        public SoPickableObjectInventoryData<SO_ENUM, INV_ENUM> CurrItemSo => _currentScriptableItem;
        public bool HasData => _defaultScriptableItem != null && !string.Equals(_defaultScriptableItem.UniqueID, ItemId) && CurrentStackCount > 0;
        public bool IsEmpty => string.Equals(_defaultScriptableItem.UniqueID, ItemId);
        
        // events
        public event Action<IInventorySlotInfo<SO_ENUM, INV_ENUM>, int> OnSlotDataChanged;
        public event Action<int> OnSlotItemCountChanged;

        // methods
        public void Initialize(int index, SoPickableObjectInventoryData<SO_ENUM, INV_ENUM> defaultScriptableItem)
        {
            _defaultScriptableItem = defaultScriptableItem;
            slotIndex = index;
            itemCount = 0;
            ClearSlot();
        }

        public bool SetSlotData(SoPickableObjectInventoryData<SO_ENUM, INV_ENUM> itemSo, int count)
        {
            if (InventoryCategory != itemSo.InventoryCategory)
            {
                Debug.LogError($"We have initialization issue: Tried to set '{ItemId}'({inventorySpecificType}) slot with mismatched inventory type '{itemSo.InventoryCategory}' for slot index: {slotIndex}");	
                return false;
            }

            if (count <= 0)
            {
	            ClearSlot();
	            Debug.LogError($"Cannot Set Data with count '{count}' for item '{itemSo.UniqueID}' in slot index: {slotIndex}, use {nameof(ClearSlot)} instead");
                return false;
            }
            else if(count > 1 && !IsStackable)
            {
	            Debug.LogError($"Cannot Set Data with count '{count}' for item '{itemSo.UniqueID}' in slot index: {slotIndex}, Item is not stackable");
	            return false;
            }
            if (count > itemSo._maxItemStackCount)
            {
	            Debug.LogError($"Item count '{count}' exceeds max slot stack size '{itemSo._maxItemStackCount}' for item '{itemSo.UniqueID}' in slot index: {slotIndex}");
	            return false;
            }
            
            _currentScriptableItem = itemSo;
            displayName = itemSo._displayName;
            inventorySpecificType = itemSo.InventoryCategory;
            maxSlotStackSize = itemSo._maxItemStackCount;
            itemCount = count;
            
            OnSlotDataChanged?.Invoke(this, itemCount);
            return true;
        }
        
        public bool UpdateSlotCount(int countOfItems) // TODO: Need to remove `So_InventoryItem itemSo` from parameters
        {
            if (HasData)
            {
                // if we have valid data, validate the new scriptable item received as parameter
                if (!IsStackable)
                {
                    Debug.LogError($"Tried to update '{SlotIndex}'th slot with invalid data '{ItemId}' of stack count '{countOfItems}' when item is not stackable");
                    return false;
                }

                if (countOfItems <= 0)
                {
	                Debug.LogError($"Cannot update slot with count '{countOfItems}' for item '{ItemId}' in slot index: {slotIndex}, use {nameof(ClearSlot)} instead");
                    return false;
                }
                else if(countOfItems > MaxSlotStackCount)
                {
	                Debug.LogError($"Cannot update slot with count '{countOfItems}' for item '{ItemId}' in slot index: {slotIndex}, Exceeds max slot stack size '{MaxSlotStackCount}'");
	                return false;
                }
            }
            else
            {
	            Debug.LogWarning($"We should not call {nameof(UpdateSlotCount)} without item data, It would be better to call {nameof(SetSlotData)}");
                return false;
            }

            itemCount = countOfItems; // move this line to an abstract method if we need a virual method for different update logics
            OnSlotItemCountChanged?.Invoke(itemCount);
            return true;
        }

        public virtual void ClearSlot()
        {
            inventorySpecificType = _defaultScriptableItem.InventoryCategory;
            displayName = _defaultScriptableItem._displayName;
            maxSlotStackSize = _defaultScriptableItem._maxItemStackCount;
            _currentScriptableItem = _defaultScriptableItem;
            itemCount = 0;
            OnSlotDataChanged?.Invoke(this, itemCount);
        }

        public virtual bool HasItem(SoPickableObjectInventoryData<,> itemSo)
        {
            return string.Equals(itemSo.UniqueID, ItemId) && itemCount > 0;
        }

        public InventorySlotData ExportData()
        {
	        return new InventorySlotData()
	        {
		        index = SlotIndex,
		        itemCount = CurrentStackCount,
		        itemId = ItemId,
		        defaultId = EmptyItemSo.UniqueID
	        };
        }

        public bool RestoreData(InventorySlotData data)
        {
	        SoPickableObjectInventoryData<SO_ENUM, INV_ENUM> dataItem = SoPickableObjectInventoryData<SO_ENUM, INV_ENUM>.GetItem(data.itemId);
	        SoPickableObjectInventoryData<SO_ENUM, INV_ENUM> emptyItem = SoPickableObjectInventoryData<SO_ENUM, INV_ENUM>.GetItem(data.defaultId);
	        
	        if(dataItem != null && emptyItem != null)
	        {
			    Initialize(data.index, emptyItem);
		        SetSlotData(dataItem, data.itemCount);
		        return true;
	        }

	        if (dataItem == null)
	        {
		        Debug.LogError($"Could not find which item was occupying this slot({data.index}) when we saved the data");
	        }

	        if (emptyItem == null)
	        {
		        Debug.LogError($"Could not find which item was default item for inventory slot for type: {inventorySpecificType}");
	        }
	        return false;
        }
    }
}
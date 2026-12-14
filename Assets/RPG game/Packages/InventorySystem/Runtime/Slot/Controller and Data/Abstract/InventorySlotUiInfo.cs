using System;
using TGL.RPG.IdentityRegistry;
using TGL.RPG.Items.InventorySystem.Data;
using TGL.RPG.Items.InventorySystem.Samples;
using UnityEngine;

namespace TGL.RPG.Items.InventorySystem
{
    [Serializable]
    public abstract class InventorySlotUiInfo : IInventorySlotInfo // So_InventoryData
    {
        // variables
        protected InventoryType inventorySpecificType;
        protected string displayName;
        protected int maxSlotStackSize;
        protected int itemCount;
        protected int slotIndex;
        protected So_InventoryItem _defaultScriptableItem;
        protected So_InventoryItem _currentScriptableItem;

        // properties
        public string ItemId => _currentScriptableItem?.UniqueID ?? string.Empty;
        public InventoryType InventorySpecificType => inventorySpecificType;
        public string DisplayName => displayName;
        public bool IsStackable => _currentScriptableItem.Stackable;
        public int MaxSlotStackCount => maxSlotStackSize;
        public bool IsFull => itemCount == maxSlotStackSize;
        public int CurrentStackCount => itemCount;
        public int SlotIndex => slotIndex;
        public So_InventoryItem EmptyItemSo => _defaultScriptableItem;
        public So_InventoryItem CurrItemSo => _currentScriptableItem;
        public bool HasData => _defaultScriptableItem != null && !string.Equals(_defaultScriptableItem.UniqueID, ItemId) && CurrentStackCount > 0;
        public bool IsEmpty => string.Equals(_defaultScriptableItem.UniqueID, ItemId);
        
        // events
        public event Action<IInventorySlotInfo, int> OnSlotDataChanged;
        public event Action<int> OnSlotItemCountChanged;

        // methods
        public void Initialize(int index, So_InventoryItem defaultScriptableItem)
        {
            _defaultScriptableItem = defaultScriptableItem;
            slotIndex = index;
            itemCount = 0;
            ClearSlot();
        }

        public bool SetSlotData(So_InventoryItem itemSo, int count)
        {
            if (inventorySpecificType != itemSo.InventorySpecificType)
            {
                Debug.LogError($"We have initialization issue: Tried to set '{ItemId}'({inventorySpecificType}) slot with mismatched inventory type '{itemSo.InventorySpecificType}' for slot index: {slotIndex}");	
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
            if (count > itemSo.maxItemStackCount)
            {
	            Debug.LogError($"Item count '{count}' exceeds max slot stack size '{itemSo.maxItemStackCount}' for item '{itemSo.UniqueID}' in slot index: {slotIndex}");
	            return false;
            }
            
            _currentScriptableItem = itemSo;
            displayName = itemSo.DisplayName;
            inventorySpecificType = itemSo.InventorySpecificType;
            maxSlotStackSize = itemSo.maxItemStackCount;
            itemCount = count;
            
            OnSlotDataChanged?.Invoke(this, itemCount);
            return true;
        }
        
        public bool UpdateSlotData(int countOfItems) // TODO: Need to remove `So_InventoryItem itemSo` from parameters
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
	            Debug.LogWarning($"We should not call {nameof(UpdateSlotData)} without item data, It would be better to call {nameof(SetSlotData)}");
                return false;
            }

            itemCount = countOfItems; // move this line to an abstract method if we need a virual method for different update logics
            OnSlotItemCountChanged?.Invoke(itemCount);
            return true;
        }

        public virtual void ClearSlot()
        {
            inventorySpecificType = _defaultScriptableItem.InventorySpecificType;
            displayName = _defaultScriptableItem.DisplayName;
            maxSlotStackSize = _defaultScriptableItem.maxItemStackCount;
            _currentScriptableItem = _defaultScriptableItem;
            itemCount = 0;
            OnSlotDataChanged?.Invoke(this, itemCount);
        }

        public virtual bool HasItem(So_InventoryItem itemSo)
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
	        So_InventoryItem dataItem = So_InventoryItem.GetItem(data.itemId);
	        So_InventoryItem emptyItem = So_InventoryItem.GetItem(data.defaultId);
	        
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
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
        public bool IsStackable => maxSlotStackSize > 1;
        public int MaxSlotStackCount => maxSlotStackSize;
        public bool IsFull => itemCount == maxSlotStackSize;
        public int CurrentStackCount => itemCount;
        public int SlotIndex => slotIndex;
        public So_InventoryItem EmptyItemSo => _defaultScriptableItem;
        public So_InventoryItem CurrItemSo => _currentScriptableItem;
        public bool HasData => _defaultScriptableItem != null && !string.Equals(_defaultScriptableItem.UniqueID, ItemId) && itemCount > 0;
        public bool IsEmpty => string.Equals(_defaultScriptableItem.UniqueID, ItemId);
        
        // events
        public event Action<IInventorySlotInfo, int> OnSlotDataChanged;
        
	    // Constructor
	    // public static abstract IInventorySlotInfo GetNewObject();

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
	            Debug.LogError($"Cannot Set Data with count '{count}' for item '{itemSo.UniqueID}' in slot index: {slotIndex}");
                return false;
            }
            _currentScriptableItem = itemSo;
            displayName = itemSo.DisplayName;
            inventorySpecificType = itemSo.InventorySpecificType;
            maxSlotStackSize = itemSo.maxItemStackCount;
            itemCount = count;
            if (itemCount > maxSlotStackSize)
            {
	            Debug.LogError($"Item count '{itemCount}' exceeds max slot stack size '{maxSlotStackSize}' for item '{ItemId}' in slot index: {slotIndex}");
	            return false;
            }
            return true;
        }
        
        public bool UpdateSlotData(So_InventoryItem itemSo, int countOfItems)
        {
            if (HasData)
            {
                // if we have valid data, validate the new scriptable item received as paramenter
                if (!IsValidItem(itemSo))
                {
                    Debug.LogError($"Tried to update '{ItemId}' slot with invalid data '{itemSo}' for slot index: {slotIndex}");
                    return false;
                }

                if (countOfItems <= 0)
                {
	                Debug.LogError($"Cannot update slot with count '{countOfItems}' for item '{itemSo.UniqueID}' in slot index: {slotIndex}");
                    return false;
                }
            }
            else
            {
	            Debug.LogWarning($"We should not call {nameof(UpdateSlotData)} with new items, It would be better to call {nameof(SetSlotData)}");
                // if we don't have valid data, just set the new scriptable item received as parameter
                if (!SetSlotData(itemSo, countOfItems))
                {
                    return false;
                }
            }

            itemCount = countOfItems; // move this line to an abstract method if we need a virual method for different update logics
            OnSlotDataChanged?.Invoke(this, itemCount);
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

        protected virtual bool IsValidItem(So_InventoryItem itemSo)
        {
            return string.Equals(itemSo.UniqueID, ItemId);
        }

        public virtual bool HasItem(So_InventoryItem itemSo)
        {
            return string.Equals(itemSo.UniqueID, ItemId) && itemCount > 0;
        }
    }
}
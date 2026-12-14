using System;
using System.Collections.Generic;
using System.Linq;
using JetBrains.Annotations;
using TGL.RPG.Items.InventorySystem.Data;
// using UnityEngine;

namespace TGL.RPG.Items.InventorySystem.Samples
{
    public abstract class InventoryPlayerService : IInventoryService
    {
#region Variables
        protected IInventoryGridUiInfo gridUiInfo;
        protected So_InventoryItem _defaultOrNullItemSo;
        protected List<So_InventoryItem> _allInventoryItemsSo;
        protected Dictionary<string, So_InventoryItem> inventoryItemsDict = new Dictionary<string, So_InventoryItem>(); // TODO: Need to update the list when we add slots or update slots
        protected bool _initialized;
#endregion  Variables

#region Properties
        public IInventoryGridUiInfo InventoryInfo => gridUiInfo;
        public So_InventoryItem DefaultOrNullItemSo => _defaultOrNullItemSo;
        public List<So_InventoryItem> AllInventoryItemsSo => _allInventoryItemsSo;
        public Dictionary<string, So_InventoryItem> AllInventoryItemsDict => inventoryItemsDict; // TODO: Need to update the list when we add slots or update slots
        public Dictionary<So_InventoryItem, int> AllInventoryItemsCountDict => AllInventoryItemsSo.Distinct().ToDictionary(x => x, x => gridUiInfo.GetTotalItemCount(x));
        public event Action<IInventoryGridUiInfo> OnInventoryDataChanged;
        public abstract InventoryType InventorySpecificType { get; }

        #endregion Properties

#region GenericMethods
        public void Initialize(IInventoryGridUiInfo gridObj, int slotSize, So_InventoryItem defaultOrNullItem)
        {
            gridUiInfo = gridObj; // gridData = Activator.CreateInstance<IInventoryGridData>();
            if (defaultOrNullItem.InventorySpecificType != InventorySpecificType)
            {
	            UnityEngine.Debug.LogError($"Cannot initialize inventory of type {InventorySpecificType} as the default item is of {defaultOrNullItem.InventorySpecificType} Type.");
	            return;
            }
            gridUiInfo.InitializeData(slotSize, defaultOrNullItem);
            _defaultOrNullItemSo = defaultOrNullItem;
            _allInventoryItemsSo = new List<So_InventoryItem>();
            inventoryItemsDict = new Dictionary<string, So_InventoryItem>();
            
            OnInventoryDataChanged?.Invoke(InventoryInfo);// initialize player service
            _initialized = true;
        }

        public void DeInitialize()
        {
	        _defaultOrNullItemSo = null;
	        _allInventoryItemsSo = null;
	        inventoryItemsDict = null;
	        _initialized = false;
	        OnInventoryDataChanged?.Invoke(InventoryInfo); // de-initialize player service
	        gridUiInfo.DeInitialize();
	        gridUiInfo = null;
        }

        public void ClearInventory()
        {
            if (!_initialized)
            {
                return;
            }
            
            gridUiInfo.ClearInventory();
            _allInventoryItemsSo.Clear();
            inventoryItemsDict.Clear();
            OnInventoryDataChanged?.Invoke(InventoryInfo); // clear inventory
        }

        [CanBeNull]
        public List<IInventorySlotInfo> GetAllItemSlots()
        {
	        return gridUiInfo.GetAllSlotsUi();
        }
#endregion GenericMethods

#region functionalMethods
        public bool CanAddItem(So_InventoryItem itemSo)
        {
            if (!_initialized)
            {
	            UnityEngine.Debug.LogError($"Cannot check CanAddItem for uninitialized inventory of type {InventorySpecificType}.");
                return false;
            }

            if (_defaultOrNullItemSo == itemSo)
            {
	            UnityEngine.Debug.LogError($"Cannot add default item to inventory of type {InventorySpecificType}.");
                return false;
            }
            
            // if we have at least one empty slot, we can add the item as the count is 1
            if (gridUiInfo.HasEmptySlot())
            {
	            return true;
            }
            
            // if no empty slots, we check if the same item is available and can be stacked
            if (gridUiInfo.CanStackItemInAnyExistingSlot(itemSo, 1))
            {
	            return true;
            }
            
            return false;
        }

        public bool CanAddItems(So_InventoryItem itemSo, int count)
        {
            if (!_initialized)
            {
	            UnityEngine.Debug.LogError($"Cannot check CanAddItem for uninitialized inventory of type {InventorySpecificType}.");
                return false;
            }

            if (_defaultOrNullItemSo == itemSo)
            {
	            UnityEngine.Debug.LogError($"Cannot add default item to inventory of type {InventorySpecificType}.");
                return false;
            }
            
            // we check if the same item is available and can be stacked in all available slots
            if (gridUiInfo.CanStackItemInAllExistingSlots(itemSo, count))
            {
                return true;
            }
            
            // if we cannot stack in existing slots, we check if we can add items in existing as well as empty slots together
            if (gridUiInfo.CanAddItemsWithinAvailableSlots(itemSo, count))
            {
                return true;
            }
            
            // if we cannot add the items, return false
            return false;
        }

        public bool TryAddItem(So_InventoryItem itemSo)
        {
            if (!CanAddItem(itemSo))
            {
                return false;
            }
            
            bool added = gridUiInfo.AddItem(itemSo);
            if (added && !_allInventoryItemsSo.Contains(itemSo))
            {
	            _allInventoryItemsSo.Add(itemSo);
            }
            return added;
        }

        public bool TryAddItems(So_InventoryItem itemSo, int count)
        {
	        if (!CanAddItems(itemSo, count))
	        {
		        return false;
	        }
	        bool added = gridUiInfo.AddItems(itemSo, count);
	        if (added && !_allInventoryItemsSo.Contains(itemSo))
	        {
		        _allInventoryItemsSo.Add(itemSo);
	        }
	        return added;
        }

        public bool TryRemoveItem(So_InventoryItem itemSo)
        {
	        if (!_initialized)
	        {
		        UnityEngine.Debug.LogError($"Cannot try to remove item for uninitialized inventory of type {InventorySpecificType}.");
		        return false;
	        }

	        if (_defaultOrNullItemSo == itemSo)
	        {
		        UnityEngine.Debug.LogError($"Cannot remove default item from inventory of type {InventorySpecificType}.");
		        return false;
	        }

	        // if the grid does not have a total count higher or equal to quantity, we cannot remove any items
	        if (gridUiInfo.GetTotalItemCount(itemSo) < 1)
	        {
		        return false;
	        }
	        
	        bool removed = gridUiInfo.RemoveItem(itemSo);
	        if (removed && gridUiInfo.GetTotalItemCount(itemSo) == 0 && _allInventoryItemsSo.Contains(itemSo))
	        {
		        _allInventoryItemsSo.Remove(itemSo);
	        }
	        return removed;
        }

        public bool TryRemoveItems(So_InventoryItem itemSo, int count)
        {
	        if (!_initialized)
	        {
		        UnityEngine.Debug.LogError($"Cannot try to remove item for uninitialized inventory of type {InventorySpecificType}.");
		        return false;
	        }

	        if (_defaultOrNullItemSo == itemSo)
	        {
		        UnityEngine.Debug.LogError($"Cannot remove default item from inventory of type {InventorySpecificType}.");
		        return false;
	        }

	        // if the grid does not have a total count higher or equal to quantity, we cannot remove any items
	        if (gridUiInfo.GetTotalItemCount(itemSo) < count)
	        {
		        return false;
	        }
	        
	        bool removed = gridUiInfo.RemoveItems(itemSo, count);
	        if (removed && gridUiInfo.GetTotalItemCount(itemSo) == 0 && _allInventoryItemsSo.Contains(itemSo))
	        {
		        _allInventoryItemsSo.Remove(itemSo);
	        }
	        return removed;
        }

        protected bool AggregateInventorySlotsForOneItem(So_InventoryItem itemSo)
        {
	        if (!_initialized)
	        {
		        UnityEngine.Debug.LogError($"Cannot try to Aggregate item for uninitialized inventory of type {InventorySpecificType}.");
		        return false;
	        }

	        if (_defaultOrNullItemSo == itemSo)
	        {
		        UnityEngine.Debug.LogError($"Cannot aggregate default item from inventory of type {InventorySpecificType}.");
		        return false;
	        }

	        if (!itemSo.Stackable)
	        {
		        UnityEngine.Debug.LogError($"Cannot aggregate non-stackable item({itemSo.DisplayName}) from inventory of type {InventorySpecificType}.");
		        return false;
	        }
	        
	        // Merge all slots with same Items so that we do not use too many slots when few slots are enough
	        List<IInventorySlotInfo> allSlotsWithItem = gridUiInfo.GetAllSlotsUi().Where(x=> x.CurrItemSo.UniqueID == itemSo.UniqueID).ToList(); // TODO: Might be wrong - sameItemSlots
	        int totalItemCount = gridUiInfo.GetTotalItemCount(itemSo);
	        int numberOfSlotsBeingUsed = allSlotsWithItem.Count();
	        
	        // calculate how many slots are needed to store all actual items
	        int countOfSlotsNeeded = (int)Math.Ceiling((double)totalItemCount / itemSo.maxItemStackCount);
            
	        // calculate extra slots being used, if any
	        int extraSlotsBeingUsed = numberOfSlotsBeingUsed - countOfSlotsNeeded;
	        
	        // Variables to sort the grid slots
	        int itemsAdded = 0;
	        int itemsToAddInThisSlot = 0;
	        
	        if (extraSlotsBeingUsed == 0) // No Additional Slots are being used, we can just update the counter on all slots being used.
	        {
		        for (int i = 0; i < countOfSlotsNeeded; i++)
		        {
			        itemsToAddInThisSlot = Math.Min(itemSo.maxItemStackCount, totalItemCount - itemsAdded);

			        if (itemsToAddInThisSlot == 0 && itemsAdded == totalItemCount)
			        {
				        return true;
			        }

			        if (allSlotsWithItem[i].UpdateSlotData(itemsToAddInThisSlot))
			        {
				        itemsAdded += itemsToAddInThisSlot;
			        }
			        else
			        {
				        UnityEngine.Debug.LogError($"We were expecting to be able to add item {itemSo.name}({itemsToAddInThisSlot}) to inventory of type {InventorySpecificType} but something went wrong.", itemSo);
				        return false;
			        }
		        }
		        return true;
	        }
	        else // we have extra slots
	        {
		        int firstExtraSlotCountIndex = allSlotsWithItem.Count - extraSlotsBeingUsed; // 10 total, 3 extra-> 7,8,9 => 7
		        
		        // clear extra slots from the end
		        for (int i = firstExtraSlotCountIndex; i < allSlotsWithItem.Count ; i++)
		        {
			        allSlotsWithItem[i].ClearSlot();
		        }
		        
		        // re-distribute items in the needed slots
		        for (int i = 0; i < countOfSlotsNeeded; i++)
		        {
			        itemsToAddInThisSlot = Math.Min(itemSo.maxItemStackCount, totalItemCount - itemsAdded);

			        if (itemsToAddInThisSlot == 0 && itemsAdded == totalItemCount)
			        {
				        return true;
			        }
			        
			        if (allSlotsWithItem[i].UpdateSlotData(itemsToAddInThisSlot))
			        {
				        itemsAdded += itemsToAddInThisSlot;
			        }
			        else
			        {
				        UnityEngine.Debug.LogError($"We were expecting to be able to add item {itemSo.name} to inventory of type {InventorySpecificType} but something went wrong.", itemSo);
				        return false;
			        }
		        }
	        }
	        throw new Exception($"Cannot aggregate items for type {InventorySpecificType}., we did not hit any of the known error or success case");
	        return false;
        }

        protected bool RebuildInventoryAsSorted()
        {
	        throw new NotImplementedException("Re-Order all items so that we use least number of slots");
	        return false;
        }
        
#endregion functionalMethods
    }
}
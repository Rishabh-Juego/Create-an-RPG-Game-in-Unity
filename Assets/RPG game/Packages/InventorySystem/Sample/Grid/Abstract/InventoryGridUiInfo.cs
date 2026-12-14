using System;
using System.Collections.Generic;
using System.Linq;
using TGL.RPG.Items.InventorySystem.Data;
using UnityEngine;

// using UnityEngine;

namespace TGL.RPG.Items.InventorySystem.Samples
{
    [Serializable]
    public abstract class InventoryGridUiInfo : IInventoryGridUiInfo
    {
#region Variables
        protected InventoryType inventorySpecificType;
        protected List<IInventorySlotInfo> slotDataItems;
        protected int totSlotsCount;
        protected Dictionary<int, IInventorySlotInfo> slotDataDictionary = new Dictionary<int, IInventorySlotInfo>();
#endregion Variables

#region Properties
        public InventoryType InventorySpecificType => inventorySpecificType;
        public int TotSlotsCount => totSlotsCount;
        public abstract IInventorySlotInfo CreateSlotInstance();
#endregion Properties
        
#region GenericMethods
        public List<IInventorySlotInfo> GetAllSlotsUi()
        {
            return slotDataItems;
        }

        public virtual void InitializeData(int slotsCount, SoPickableObjectInventoryDB<,> defaultOrNullItem)
        {
	        totSlotsCount = slotsCount;
	        inventorySpecificType = defaultOrNullItem.InventoryCategory;
            slotDataItems = new List<IInventorySlotInfo>(slotsCount);
            IInventorySlotInfo tempSlot;
            for(int i=0; i < slotsCount; i++)
            {
	            tempSlot = CreateSlotInstance();
	            slotDataItems.Add(tempSlot);
	            tempSlot.Initialize(i, defaultOrNullItem);
                slotDataDictionary[i] = slotDataItems[i];
            }
        }
        
        public void UpdateSlotData(int index, SoPickableObjectInventoryDB<,> itemSo, int count)
        {
	        if (count <= 0)
	        {
		        slotDataItems[index].ClearSlot();
		        return;
	        }

	        if (index >= 0 && index < slotDataDictionary.Count && itemSo != null)
	        {
		        if (slotDataItems[index].CurrentStackCount > 0)
		        {
			        slotDataItems[index].UpdateSlotCount(count);
		        }
		        else
		        {
			        slotDataItems[index].SetSlotData(itemSo, count);
		        }
	        }
	        else
	        {
		        Debug.LogError($"could not {nameof(UpdateSlotData)} for item {itemSo._displayName} at index {index} with count {count}");
	        }
        }

        public void ClearInventory()
        {
	        foreach(var slot in slotDataItems)
	        {
		        slot.ClearSlot();
	        }
        }

        public void DeInitialize()
        {
	        totSlotsCount = 0;
	        inventorySpecificType = InventoryType.Undefined;
	        int slotsCount = slotDataItems.Count;
	        for(int index=0; index < slotsCount; index++)
	        {
		        slotDataItems[index].ClearSlot();
	        }
	        slotDataDictionary = new Dictionary<int, IInventorySlotInfo>();
	        slotDataItems = null;
        }
#endregion GenericMethods

#region functionalMethods
        
#region InventoryInfoQueries
        public int GetTotalItemCount(SoPickableObjectInventoryDB<,> itemSo)
        {
            int totalCount = 0;
            foreach(var slot in slotDataItems)
            {
                if (slot.HasItem(itemSo))
                {
                    totalCount += slot.CurrentStackCount;
                }
            }
            return totalCount;
        }

        public bool HasEmptySlot()
        {
            return slotDataItems.Any(x => x.IsEmpty);
        }

        public bool HasEmptySlot(out int emptySlotCount)
        {
            emptySlotCount = 0;
            foreach(var slot in slotDataItems)
            {
                if (slot.IsEmpty)
                {
                    emptySlotCount++;
                }
            }
            return emptySlotCount > 0;
        }

        public IInventorySlotInfo GetSlotAtIndex(int index)
        {
	        if (index >= 0 && index < slotDataDictionary.Count)
	        {
		        return slotDataDictionary[index];
	        }
	        return null;
        }
#endregion InventoryInfoQueries

#region InventoryActionQueries
        public bool CanStackItemInAnyExistingSlot(SoPickableObjectInventoryDB<,> itemSo, int itemCount)
        {
            bool canStack = false;
            foreach (var slot in slotDataItems)
            {
                if (slot.HasItem(itemSo) && slot.IsStackable && !slot.IsFull && slot.CurrentStackCount + itemCount <= slot.MaxSlotStackCount)
                {
                    canStack = true;
                    break;
                }
            }
            return canStack;
        }

        public bool CanStackItemInAllExistingSlots(SoPickableObjectInventoryDB<,> itemSo, int itemCount)
        {
            bool canStack = false;
            int itemCountLeft = itemCount;
            foreach (var slot in slotDataItems)
            {
                if (slot.HasItem(itemSo) && slot.IsStackable && !slot.IsFull)
                {
                    int availableSpace = slot.MaxSlotStackCount - slot.CurrentStackCount;
                    if (availableSpace >= itemCountLeft)
                    {
                        canStack = true;
                        break;
                    }
                    else
                    {
                        itemCountLeft -= availableSpace;
                    }
                }
            }

            return canStack;
        }
        
        public bool CanAddItemsWithinAvailableSlots(SoPickableObjectInventoryDB<,> itemSo, int itemCount)
        {
            bool canAdd = false;
            int itemCountLeft = itemCount;
            int availableSpaceCount = 0;
            bool stackableSpaceFound = false;
            foreach (var slot in slotDataItems)
            {
                if (slot.HasItem(itemSo) && slot.IsStackable && !slot.IsFull)
                {
                    availableSpaceCount = slot.MaxSlotStackCount - slot.CurrentStackCount;
                    stackableSpaceFound = true;
                }
                else if (slot.IsEmpty)
                {
                    availableSpaceCount = slot.MaxSlotStackCount;
                    stackableSpaceFound = true;
                }

                if (stackableSpaceFound)
                {
                    if (availableSpaceCount >= itemCountLeft)
                    {
                        canAdd = true;
                        break;
                    }
                    else
                    {
                        itemCountLeft -= availableSpaceCount;
                    }
                    stackableSpaceFound = false;
                }
            }

            return canAdd;
        }

        public bool CanRemoveItemsFromAnyExistingSlot(SoPickableObjectInventoryDB<,> itemSo, int itemCount)
        {
	        bool canRemove = false;
	        foreach (var slot in slotDataItems)
	        {
		        if (slot.HasItem(itemSo) && slot.CurrentStackCount > itemCount)
		        {
			        canRemove = true;
			        break;
		        }
	        }
	        return canRemove;
        }
        public bool CanRemoveItemsWithinAvailableSlots(SoPickableObjectInventoryDB<,> itemSo, int itemCount)
        {
	        int itemCountLeft = itemCount;
	        bool canRemove = false;
	        
	        foreach (var slot in slotDataItems)
	        {
		        if (slot.HasItem(itemSo))
		        {
			        if (slot.CurrentStackCount >= itemCountLeft)
			        {
				        canRemove = true;
				        break;
			        }
			        else
			        {
				        itemCountLeft -= slot.CurrentStackCount;
			        }
		        }
	        }

	        return canRemove;
        }
#endregion InventoryActionQueries
        
#region InventoryActions
        public virtual bool AddItem(SoPickableObjectInventoryDB<,> itemSo)
        {
	        bool addedInInventory = false;
	        if (!CanAddItemsWithinAvailableSlots(itemSo, 1))
	        {
		        return addedInInventory;
	        }
	        
            // add the item in first slot with same item and available space
            for(int index=0; index<slotDataItems.Count; index++)
            {
                if(slotDataItems[index].HasItem(itemSo) && slotDataItems[index].IsStackable && !slotDataItems[index].IsFull)
                {
                    slotDataItems[index].UpdateSlotCount(slotDataItems[index].CurrentStackCount + 1);
                    addedInInventory = true;
                    break;
                }
            }
            
            // if not found, add in first empty slot
            for (int index = 0; index < slotDataItems.Count; index++)
            {
                if (slotDataItems[index].IsEmpty)
                {
                    slotDataItems[index].SetSlotData(itemSo, 1);
                    addedInInventory = true;
                    break;
                }
            }

            if (!addedInInventory)
            {
	            throw new ArgumentException($"{nameof(AddItem)}() returned false, but {nameof(CanAddItemsWithinAvailableSlots)} is true, something went wrong");
            }
            
            return addedInInventory;
            // throw new ArgumentException($"Could not add item '{itemData.DisplayName}' to inventory of type '{inventoryType}' - no available slot found.");
        }

        public virtual bool AddItems(SoPickableObjectInventoryDB<,> itemSo, int origQuantity)
        {
	        int quantity = origQuantity;
	        bool addedInInventory = false;
	        if (!CanAddItemsWithinAvailableSlots(itemSo, quantity))
	        {
		        return addedInInventory;
	        }
	        
	        // add the item in exiting slots with same item and available space
	        for(int index=0; index<slotDataItems.Count; index++)
	        {
		        if(slotDataItems[index].HasItem(itemSo) && slotDataItems[index].IsStackable && !slotDataItems[index].IsFull)
		        {
			        if (slotDataItems[index].CurrentStackCount + quantity <= slotDataItems[index].MaxSlotStackCount)
			        {
						slotDataItems[index].UpdateSlotCount(slotDataItems[index].CurrentStackCount + quantity);
						quantity = 0;
						addedInInventory = true;
						break;
			        }
			        else
			        {
				        slotDataItems[index].UpdateSlotCount(slotDataItems[index].MaxSlotStackCount);
				        quantity -= slotDataItems[index].MaxSlotStackCount - slotDataItems[index].CurrentStackCount; // item count that got filled in already filled slot
			        }
		        }
	        }

	        if (quantity == 0)
	        {
		        return addedInInventory;
	        }
	        
	        // if not found, add in first empty slot
	        for (int index = 0; index < slotDataItems.Count; index++)
	        {
		        if (slotDataItems[index].IsEmpty)
		        {
			        if (itemSo._maxItemStackCount > quantity)
			        {
				        slotDataItems[index].SetSlotData(itemSo, quantity);
				        quantity = 0;
				        addedInInventory = true;
						break;
			        }
			        else
			        {
				        slotDataItems[index].SetSlotData(itemSo, itemSo._maxItemStackCount);
				        quantity -= itemSo._maxItemStackCount; // item count that got filled in empty slot
			        }
		        }
	        }
	        
	        if (!addedInInventory || quantity != 0)
	        {
		        throw new ArgumentException($"{nameof(AddItems)}() returned false, but {nameof(CanAddItemsWithinAvailableSlots)} is true, something went wrong");
				// throw new ArgumentException($"Could not add '{quantity}' items of '{itemData.DisplayName}' to inventory of type '{inventoryType}' - available slots found to be insufficient.");
	        }
	        return addedInInventory;
        }

        public virtual bool RemoveItem(SoPickableObjectInventoryDB<,> itemSo)
        {
	        bool removedFromInventory = false;
	        if (!CanRemoveItemsFromAnyExistingSlot(itemSo, 1))
	        {
		        return removedFromInventory;
	        }

	        for (int index = 0; index < slotDataItems.Count; index++)
	        {
		        if (slotDataItems[index].HasItem(itemSo))
		        {
			        if (slotDataItems[index].CurrentStackCount == 1)
			        {
				        slotDataItems[index].ClearSlot();
			        }
			        else
			        {
				        slotDataItems[index].UpdateSlotCount(slotDataItems[index].CurrentStackCount - 1);
			        }
			        removedFromInventory = true;
			        break;
		        }
	        }

	        if (!removedFromInventory)
	        {
		        throw new ArgumentException($"{nameof(RemoveItem)}() returned false, but {nameof(CanRemoveItemsFromAnyExistingSlot)} is true, something went wrong");
	        }

	        return removedFromInventory;
        }
        
        public virtual bool RemoveItems(SoPickableObjectInventoryDB<,> itemSo, int origQuantity)
        {
	        int quantityLeft = origQuantity;
	        bool removedFromInventory = false;
	        if (!CanRemoveItemsWithinAvailableSlots(itemSo, quantityLeft))
	        {
		        return removedFromInventory;
	        }

	        for (int index = 0; index < slotDataItems.Count; index++)
	        {
		        if (slotDataItems[index].HasItem(itemSo))
		        {
			        if (slotDataItems[index].CurrentStackCount < quantityLeft)
			        {
				        quantityLeft -= slotDataItems[index].CurrentStackCount;
				        slotDataItems[index].ClearSlot();
			        }
			        else if (slotDataItems[index].CurrentStackCount > quantityLeft)
			        {
				        slotDataItems[index].UpdateSlotCount(slotDataItems[index].CurrentStackCount - quantityLeft);
				        quantityLeft = 0;
			        }
			        else // both are same
			        {
				        quantityLeft = 0;
				        slotDataItems[index].ClearSlot();
			        }
				    removedFromInventory = true;

			        if (quantityLeft == 0)
			        {
				        break;
			        }
		        }
	        }

	        if (!removedFromInventory || quantityLeft > 0)
	        {
		        throw new ArgumentException($"{nameof(RemoveItems)}() returned false, but {nameof(CanRemoveItemsWithinAvailableSlots)} is true, something went wrong");
	        }

	        return removedFromInventory;
        }
#endregion InventoryActions

#endregion functionalMethods
    }
}
